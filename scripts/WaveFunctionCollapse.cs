using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;

public partial class WaveFunctionCollapse : Node {
  [Export]
  private TileMapLayer _tileMapLayer;

  [Export(PropertyHint.File, "*.json")]
  private string _rulesFilePath = "res://wfc_rules.json";

  [Export]
  private int _resolution = 16;

  private Dictionary<Vector2I, Dictionary<Direction, List<Vector2I>>> _adjecencyRules;

  private bool[,] _visited;
  private Vector2I[,] _grid;

  private Random _rnd = new();

  public override void _Ready() {
    var parser = new WFCJsonParser();
    parser.Parse(_rulesFilePath);
    if (parser.AdjacencyRules == null) {
      return;
    }

    _adjecencyRules = parser.AdjacencyRules;

    _visited = new bool[_resolution + 1, _resolution + 1];
    _grid = new Vector2I[_resolution + 1, _resolution + 1];
    for (int y = 0; y <= _resolution; y++) {
      for (int x = 0; x <= _resolution; x++) {
        _grid[x, y] = new Vector2I(-1, -1);
      }
    }

    PlaceTiles();
  }

  private void PlaceTiles() {
    for (int y = 0; y <= _resolution; y++) {
      for (int x = 0; x <= _resolution; x++) {
        var argMin = EntropyArgMin();
        var possibleTiles = PossibleTiles(argMin);
        var tile = possibleTiles[_rnd.Next(possibleTiles.Count)];
        GD.Print(tile);
        PlaceTile(argMin, tile);
      }
    }
  }

  private void PlaceTile(Vector2I coords, Vector2I atlasCoords) {
    _tileMapLayer.SetCell(coords, 0, atlasCoords);
    if (coords != new Vector2I(-1, -1))
      _visited[coords.X, coords.Y] = true;
  }

  private Vector2I EntropyArgMin() {
    Vector2I argMin = new Vector2I(-1, -1);
    int minEntropy = 10000;
    for (int y = 0; y <= _resolution; y++) {
      for (int x = 0; x <= _resolution; x++) {
        if (_visited[x, y])
          continue;

        var coords = new Vector2I(x, y);
        int entropy = CalculateEntropy(coords);
        if (entropy < minEntropy) {
          argMin = coords;
          minEntropy = entropy;
        }
      }
    }

    return argMin;
  }

  private int CalculateEntropy(Vector2I coords) {
    return PossibleTiles(coords).Count;
  }

  private List<Vector2I> PossibleTiles(Vector2I coords) {
    Vector2I right = coords + new Vector2I(1, 0);
    Vector2I left = coords + new Vector2I(-1, 0);
    Vector2I up = coords + new Vector2I(0, 1);
    Vector2I down = coords + new Vector2I(0, -1);

    List<Vector2I> possibleTiles = PossibleTilesInDirection(right, Direction.Left);
    possibleTiles = [.. possibleTiles.Union(PossibleTilesInDirection(left, Direction.Right))];
    possibleTiles = [.. possibleTiles.Union(PossibleTilesInDirection(up, Direction.Down))];
    possibleTiles = [.. possibleTiles.Union(PossibleTilesInDirection(down, Direction.Up))];

    return possibleTiles;
  }
  
  private List<Vector2I> PossibleTilesInDirection(Vector2I coords, Direction dir) {
    if (coords.X < 0 || coords.X > _resolution || coords.Y < 0 || coords.Y > _resolution)
      return [new(-1, -1)];

    Vector2I atlasCoords = _grid[coords.X, coords.Y];
    return _adjecencyRules[atlasCoords][dir];
  }

}
