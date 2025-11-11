using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;

[Serializable]
public class TileCoordinate {
    [JsonPropertyName("x")]
    public int X { get; set; }
    
    [JsonPropertyName("y")]
    public int Y { get; set; }
    
    public Vector2I ToVector2I() => new Vector2I(X, Y);
    
    public TileCoordinate() { }
    public TileCoordinate(int x, int y) {
        X = x;
        Y = y;
    }
}

[Serializable]
public class TileNeighbors {
    [JsonPropertyName("up")]
    public List<TileCoordinate> Up { get; set; } = new List<TileCoordinate>();
    
    [JsonPropertyName("down")]
    public List<TileCoordinate> Down { get; set; } = new List<TileCoordinate>();
    
    [JsonPropertyName("left")]
    public List<TileCoordinate> Left { get; set; } = new List<TileCoordinate>();
    
    [JsonPropertyName("right")]
    public List<TileCoordinate> Right { get; set; } = new List<TileCoordinate>();
}

[Serializable]
public class TileRule {
    [JsonPropertyName("tile")]
    public TileCoordinate Tile { get; set; }
    
    [JsonPropertyName("neighbors")]
    public TileNeighbors Neighbors { get; set; }
}

[Serializable]
public class WFCRuleSet {
    [JsonPropertyName("rules")]
    public List<TileRule> Rules { get; set; } = new List<TileRule>();
    
    [JsonPropertyName("version")]
    public string Version { get; set; } = "1.0";
    
    [JsonPropertyName("metadata")]
    public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
}