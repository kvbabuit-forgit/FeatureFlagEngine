using FeatureFlag.Api.Data;
using FeatureFlag.Api.Dtos;
using FeatureFlag.Core.Entities;
using FeatureFlag.Core.Models;
using FeatureFlag.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeatureFlag.Api.Controllers;

[ApiController]
[Route("api/features")]
public class FeaturesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly FeatureEvaluator _evaluator;

    public FeaturesController(AppDbContext db)
    {
        _db = db;
        _evaluator = new FeatureEvaluator();
    }

    // Create Feature
    [HttpPost]
    public async Task<IActionResult> CreateFeature(Feature feature)
    {
        if (await _db.Features.AnyAsync(f => f.Key == feature.Key))
            return BadRequest("Feature with the same key already exists.");

        _db.Features.Add(feature);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFeature), new { key = feature.Key }, feature);
    }

    // List all features
    [HttpGet]
    public async Task<IActionResult> GetAllFeatures()
    {
        var features = await _db.Features.ToListAsync();
        return Ok(features);
    }

    // Get feature by key
    [HttpGet("{key}")]
    public async Task<IActionResult> GetFeature(string key)
    {
        var feature = await _db.Features.FirstOrDefaultAsync(f => f.Key == key);

        if (feature == null)
            return NotFound("Feature not found.");

        return Ok(feature);
    }

    // Add override (user or group)
    [HttpPost("{key}/overrides")]
    public async Task<IActionResult> AddOverride(
    string key,
    [FromBody] AddOverrideRequest request)
    {
        var featureExists = await _db.Features.AnyAsync(f => f.Key == key);
        if (!featureExists)
            return NotFound("Feature not found.");

        var exists = await _db.Overrides.AnyAsync(o =>
            o.FeatureKey == key &&
            o.Type == request.Type &&
            o.TargetId == request.TargetId);

        if (exists)
            return BadRequest("Override already exists for this target.");

        var featureOverride = new FeatureOverride
        {
            FeatureKey = key,
            Type = request.Type,
            TargetId = request.TargetId,
            Enabled = request.Enabled
        };

        _db.Overrides.Add(featureOverride);
        await _db.SaveChangesAsync();

        return Ok(featureOverride);
    }


    // Evaluate feature
    [HttpGet("{key}/evaluate")]
    public async Task<IActionResult> EvaluateFeature(
        string key,
        [FromQuery] string? userId,
        [FromQuery] List<string>? groupIds)
    {
        var feature = await _db.Features.FirstOrDefaultAsync(f => f.Key == key);
        if (feature == null)
            return NotFound("Feature not found.");

        var overrides = await _db.Overrides
            .Where(o => o.FeatureKey == key)
            .ToListAsync();

        var context = new EvaluationContext
        {
            UserId = userId,
            GroupIds = groupIds ?? new()
        };

        var result = _evaluator.IsEnabled(feature, overrides, context);

        return Ok(new
        {
            feature = key,
            enabled = result
        });
    }
}
