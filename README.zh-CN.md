<p align="right">
  <a href="./README.md">English</a> | <strong>简体中文</strong>
</p>

# 17TRACK 官方 .NET (C#) SDK

[![CI](https://github.com/17TRACK/17track-sdk-dotnet/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/17TRACK/17track-sdk-dotnet/actions/workflows/ci.yml)
[![Version](https://img.shields.io/badge/version-v2.4.0-FF6A00.svg)](https://github.com/17TRACK/17track-sdk-dotnet/releases)
[![API](https://img.shields.io/badge/17TRACK%20API-v2.4%20%2B%20AWB%20v2.0-blue.svg)](https://api.17track.net/zh-CN/doc)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](./LICENSE)

覆盖全球 **3,645+ 运输商**的官方 17TRACK API 客户端开发包，提供标准化物流状态、9 阶段里程碑、Webhook 推送验签、同步实时查询以及 **IATA 航空货运提单（AWB 2.0）**全套接口。

- **官方文档**：https://api.17track.net/zh-CN/doc
- **当前分支**：`main` — 最新版（包裹追踪 API 2.4 + 航空货运 API 2.0）
- **默认地址**：`https://api.17track.net/track/v2.4`（航空货运接口自动路由至 `/awb/v2/*`）
- **身份认证**：请求头 `17token`（默认自动读取环境变量 `17TRACK_API_KEY`）

---

## 安装

```bash
dotnet add package 17TRACK --version 2.4.0
```

> **说明**：NuGet 包名为 `17TRACK`，C# 命名空间为 `Api17Track`（C# 标识符不能以数字开头）。支持 .NET 8+，基于 `System.Text.Json`，零外部依赖。

---

## 快速开始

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

// 航空货运 AWB 2.0
var awb = await client.AirCargo.RegisterAsync(new List<AwbRegisterItem>
{
    new AwbRegisterItem { Number = "172-56846414" },
});

bool valid = WebhookVerifier.Verify(rawBody, signHeader, apiKey);
```

---

## 使用注意事项

- **`/getRealTimeTrackInfo` 的 `cacheLevel` 为整型**：`0` = 标准模式（默认，返回 3 小时内缓存，扣 1 额度），`1` = 即时模式（触发实时抓取，扣 10 额度）。
- **`/gettracklist` 时间筛选格式**：请传入**不带末尾 `Z`** 的 UTC 时间字符串（支持 `yyyy-MM-dd`、`yyyy/MM/dd`、`yyyy-MM-dd HH:mm:ss`、`yyyy-MM-dd'T'HH:mm:ss`）。
- **批量上限**：单次批量请求最多 **40 个单号**（实时查询接口每次仅限 **1 个单号**）。
- **自动重试**：遇到 `429` 或 `5xx` 瞬时故障时自动退避重试（可通过 `maxRetries` 调整，默认 `2` 次）。
- **Webhook 验签算法**：`sha256("{rawRequestBody}/{apiKey}")`（小写十六进制，与请求头 `sign` 做常量时间比对）。
- **自定义接口地址**：对接测试/沙箱环境时，可直接覆盖 `baseUrl` / `baseURL`（CLI 使用环境变量 `_17TRACK_BASE_URL`）。

---

## API 版本与分支对应关系

版本号遵循 **`API_MAJOR.API_MINOR.SDK_PATCH`** 规则——直接选择与你对接的 API 版本一致的主次版本号即可：

| API 版本 | 仓库分支 | SDK 版本 | 包名 / 模块路径 | 接口前缀 | 状态 |
| --- | --- | --- | --- | --- | --- |
| `v2.4` | `main` | `v2.4.0` | `17TRACK` | `/track/v2.4` + `/awb/v2` | 最新版（包裹追踪 API 2.4 + 航空货运 API 2.0） |
| `v2.2` | `api/v2.2` | `v2.2.0` | `17TRACK` | `/track/v2.2` | 历史版本（包裹追踪 API 2.2） |
| `v2.1` | `api/v2.1` | `v2.1.0` | `17TRACK` | `/track/v2.1` | 历史版本（包裹追踪 API 2.1） |
| `v2.0` | `api/v2.0` | `v2.0.0` | `17TRACK` | `/track/v2` | 历史版本（包裹追踪 API 2.0） |
| `v1.0` | `api/v1.0` | `v1.0.0` | `17TRACK` | `/track/v1` | 已弃用（包裹追踪 API 1.0） |

---

## 仓库维护说明

本仓库由 17TRACK 官方 OpenAPI 规范自动生成，并在每次发版前经过全接口端到端校验。请勿直接手改生成代码，如遇 Bug 或建议请提交 [GitHub Issue](https://github.com/17TRACK/17track-sdk-dotnet/issues)。

更多信息请参阅 [CHANGELOG.md](./CHANGELOG.md)、[CONTRIBUTING.md](./CONTRIBUTING.md) 与 [LICENSE](./LICENSE)（MIT 开源协议）。
