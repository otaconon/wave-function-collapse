using Godot;
using System;
using System.Text.Json;
using System.Collections.Generic;

public enum Direction {
  Up,
  Down,
  Left,
  Right
}

public partial class WFCJsonParser : Node {

  public Dictionary<Vector2I, Dictionary<Direction, List<Vector2I>>> AdjacencyRules;

  public void Parse(string filePath) {
    try {
      string jsonContent = LoadJsonFile(filePath);
      if (string.IsNullOrEmpty(jsonContent)) {
        GD.PrintErr("Failed to load rules file");
        return;
      }

      var options = new JsonSerializerOptions {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
      };

      WFCRuleSet ruleSet = JsonSerializer.Deserialize<WFCRuleSet>(jsonContent, options);

      if (ruleSet == null) {
        GD.PrintErr("Failed to deserialize rules");
        return;
      }

      ConvertToAdjacencyRules(ruleSet);

      GD.Print($"Successfully loaded {ruleSet.Rules.Count} tile rules (version {ruleSet.Version})");

    }
    catch (JsonException e) {
      GD.PrintErr($"JSON parsing error: {e.Message}");
    }
    catch (System.Exception e) {
      GD.PrintErr($"Unexpected error loading rules: {e.Message}");
    }
  }

  private string LoadJsonFile(string path) {
    var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
    if (file == null) {
      GD.PrintErr($"Cannot open file: {path}");
      return null;
    }

    string content = file.GetAsText();
    file.Close();
    return content;
  }

  private void ConvertToAdjacencyRules(WFCRuleSet ruleSet) {
    AdjacencyRules = new Dictionary<Vector2I, Dictionary<Direction, List<Vector2I>>>();

    foreach (var rule in ruleSet.Rules) {
      if (rule.Tile == null || rule.Neighbors == null) {
        GD.PrintErr("Skipping invalid rule with null tile or neighbors");
        continue;
      }

      var tileCoord = rule.Tile.ToVector2I();

      if (!AdjacencyRules.ContainsKey(tileCoord)) {
        AdjacencyRules[tileCoord] = new Dictionary<Direction, List<Vector2I>>();
      }

      AddNeighbors(tileCoord, Direction.Up, rule.Neighbors.Up);
      AddNeighbors(tileCoord, Direction.Down, rule.Neighbors.Down);
      AddNeighbors(tileCoord, Direction.Left, rule.Neighbors.Left);
      AddNeighbors(tileCoord, Direction.Right, rule.Neighbors.Right);
    }
  }

  private void AddNeighbors(Vector2I tile, Direction direction, List<TileCoordinate> neighbors) {
    if (neighbors == null || neighbors.Count == 0) return;

    if (!AdjacencyRules[tile].ContainsKey(direction)) {
      AdjacencyRules[tile][direction] = new List<Vector2I>();
    }

    foreach (var neighbor in neighbors) {
      if (neighbor != null) {
        AdjacencyRules[tile][direction].Add(neighbor.ToVector2I());
      }
    }
  }
}
