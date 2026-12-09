<p align="right">
  <strong>English</strong> | <a href="./README.zh-CN.md">简体中文</a>
</p>

# 17TRACK Official .NET (C#) SDK

[![CI](https://github.com/17TRACK/17track-sdk-dotnet/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/17TRACK/17track-sdk-dotnet/actions/workflows/ci.yml)
[![Version](https://img.shields.io/badge/version-v2.4.0-FF6A00.svg)](https://github.com/17TRACK/17track-sdk-dotnet/releases)
[![API](https://img.shields.io/badge/17TRACK%20API-v2.4%20%2B%20AWB%20v2.0-blue.svg)](https://api.17track.net/en/doc)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](./LICENSE)

Official 17TRACK API SDK for .NET 8+ / C# (async/await, System.Text.Json, zero dependencies)

Track global shipments across **3,645+ carriers** worldwide with standardized statuses, milestone timelines, webhooks, real-time queries, and **IATA Air Cargo (AWB) tracking**.

- **API Documentation:** https://api.17track.net/en/doc
- **Current Branch:** `main` — Latest (Tracking API 2.4 + Air Cargo API 2.0)
- **Default Endpoint:** `https://api.17track.net/track/v2.4` (Air Cargo automatically routes to `/awb/v2/*`)
- **Authentication:** Header `17token` (automatically reads `17TRACK_API_KEY` environment variable)

---

## Installation

```bash
dotnet add package 17TRACK --version 2.4.0
```

> **Note:** The NuGet package ID is `17TRACK` and the C# namespace is `Api17Track` (C# identifiers cannot start with digits). Targets .NET 8+ using `System.Text.Json` with zero external dependencies.

---

## Quick Start

```csharp
using System;
using System.Collections.Generic;
using Api17Track;

using var client = new Api17TrackClient(apiKey: Environment.GetEnvironmentVariable("17TRACK_API_KEY"));

var reg = await client.Tracking.RegisterAsync(new List<RegisterItem>
{
    new RegisterItem { Number = "RR123456789CN", Carrier = 3011, Tag = "ORDER-2026-001" },
});
Console.WriteLine(reg.Data?.Accepted?.Count);

var quota = await client.Quota.GetAsync();
Console.WriteLine($"Remaining: {quota.Data?.QuotaRemain}");

// Air Cargo AWB 2.0
var awb = await client.AirCargo.RegisterAsync(new List<AwbRegisterItem>
{
    new AwbRegisterItem { Number = "172-56846414" },
});

bool valid = WebhookVerifier.Verify(rawBody, signHeader, apiKey);
```

---

## Important API Notes

- **`cacheLevel` is an integer** on `/getRealTimeTrackInfo`: `0` = Standard (3h cache, default, 1 quota), `1` = Instant (live carrier fetch, 10 quotas).
- **Date filter format on `/gettracklist`**: pass UTC timestamps **without** trailing `Z` (accepted formats: `yyyy-MM-dd`, `yyyy/MM/dd`, `yyyy-MM-dd HH:mm:ss`, `yyyy-MM-dd'T'HH:mm:ss`).
- **Batch limits**: up to **40 tracking numbers** per batch request (and **1** per real-time lookup).
- **Automatic retries**: transient `429` and `5xx` responses retry automatically with backoff (configurable via `maxRetries`, default `2`).
- **Webhook signature formula**: `sha256("{rawRequestBody}/{apiKey}")` (lowercase hex compared against the `sign` header in constant time).
- **Custom base URL**: pass a custom `baseUrl` / `baseURL` (or `_17TRACK_BASE_URL` for CLI) when targeting staging/sandbox endpoints.

---

## API Versions & Branch Matrix

Versioning follows **`API_MAJOR.API_MINOR.SDK_PATCH`** — pick the major.minor matching your 17TRACK API version:

| API Version | Branch | SDK Version | Package / Module | Endpoint Prefix | Status |
| --- | --- | --- | --- | --- | --- |
| `v2.4` | `main` | `v2.4.0` | `17TRACK` | `/track/v2.4` + `/awb/v2` | Latest (Tracking API 2.4 + Air Cargo API 2.0) |
| `v2.2` | `api/v2.2` | `v2.2.0` | `17TRACK` | `/track/v2.2` | Legacy (Tracking API 2.2) |
| `v2.1` | `api/v2.1` | `v2.1.0` | `17TRACK` | `/track/v2.1` | Legacy (Tracking API 2.1) |
| `v2.0` | `api/v2.0` | `v2.0.0` | `17TRACK` | `/track/v2` | Legacy (Tracking API 2.0) |
| `v1.0` | `api/v1.0` | `v1.0.0` | `17TRACK` | `/track/v1` | Deprecated (Tracking API 1.0) |

---

## Generated Repository Notice

This repository is published automatically from the official 17TRACK OpenAPI specifications and verified end-to-end before every release. Please open an [Issue](https://github.com/17TRACK/17track-sdk-dotnet/issues) for bug reports or questions rather than editing generated code directly.

See [CHANGELOG.md](./CHANGELOG.md), [CONTRIBUTING.md](./CONTRIBUTING.md), and [LICENSE](./LICENSE) (MIT).
