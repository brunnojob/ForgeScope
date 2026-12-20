<div align="center">

<img src="assets/branding/forgescope-github.png" width="112" height="112" alt="ForgeScope logo" />

# ForgeScope

[![ForgeScope illustrated animated walkthrough](assets/forgescope-walkthrough.gif)](https://brunnojob.github.io/forgescope/)

<sub>Illustrated six-stage walkthrough of the sample report. Not a live screen recording.</sub>

### A GitHub-connected inbox for CI failures, source evidence and reviewed changes.

**Monitor repositories in any language. Open the reported error, file and commit from your browser.**

[Evidence-backed tour](https://brunnojob.github.io/forgescope/#pipeline-1) · [Tutorial](https://brunnojob.github.io/forgescope/#how-it-works) · [Português](README.pt-BR.md) · [Español](README.es.md) · [Architecture](docs/ARCHITECTURE.md) · [Migration notes](docs/MIGRATION-0.3.md)

[![CI](https://github.com/brunnojob/forgescope/actions/workflows/ci.yml/badge.svg)](https://github.com/brunnojob/forgescope/actions/workflows/ci.yml)
![Java](https://img.shields.io/badge/Java-21-ed8b00)
![.NET](https://img.shields.io/badge/.NET-10-512bd4)
![MIT](https://img.shields.io/badge/license-MIT-a5edb1)

</div>

Changing unfamiliar code means reconstructing dependencies, reviewing patches, reading CI logs and finding maintenance work across separate tools. ForgeScope puts those evidence streams into one local investigation report.

**Version 0.3 migrates application logic to Java and C#. Python and Node are no longer runtime or build requirements.** HTML/CSS remain presentation formats. The portable report uses native HTML/CSS for language navigation and a six-step guided tour. The interactive localhost workbench runs its application logic in C# on ASP.NET Core.

## Notifications: start in the browser

Sign in to the [ForgeScope Hub](https://forgescope-hub.thankfulmoss-3d30be42.canadacentral.azurecontainerapps.io/), open **Repositories**, and choose **Monitor CI failures**. The Notifications inbox groups failed runs by repository, with search, unread, saved and done states. Expand an alert to see the GitHub annotation or parsed job diagnostic, the source location when available, and links to the exact commit and run attempt. No terminal is required for this monitoring flow.

Monitoring accepts repositories in **any language** because it consumes GitHub Actions results, check annotations and job logs. This includes diagnostics from existing compiler, test, dependency, secret-scanning and infrastructure checks when they publish that evidence. It does not introduce a new vulnerability database or cost estimator. Source dependency analysis remains analyzer-specific (currently Java and C#); unsupported semantic analysis is not presented as complete.

See [notification setup, limits and deployment](docs/NOTIFICATIONS.md). The server update and additive database migration must be deployed before this new inbox appears on an existing installation.

## GitHub-connected Hub

[**Open ForgeScope Hub**](https://forgescope-hub.thankfulmoss-3d30be42.canadacentral.azurecontainerapps.io/) · [Container image](https://github.com/users/brunnojob/packages/container/package/forgescope-hub)

The new **[ForgeScope Hub](docs/HUB.md)** adds GitHub sign-in, repository cards, commit-bound investigations, optional GitHub Actions log imports, persistent PostgreSQL history, versioned repair plans and reviewed-patch validation through a trusted local runner. Its server-rendered interface supports EN/PT-BR/ES and light/dark themes.

**Flow:** GitHub → source/diff/CI evidence → plan and anchored blockers → approval of the exact revision → explicit local tests before/after → recorded result. Changing a plan or patch resets review readiness. The Hub never executes repository tests on its cloud host.

Build `dotnet/ForgeScope.Hub` with .NET 10 or use the root Dockerfile. See the **[Azure, OAuth and runner setup](docs/HUB.md)** before deploying. The Hub requires a registered GitHub OAuth App, an existing PostgreSQL connection and persistent server keys. These deployment settings are not provisioned by a commit. GitHub Pages remains the static sample report; it cannot host login or the database API.

## Unified investigation pipeline

ForgeScope runs a **local Java/.NET investigation** and presents its evidence in one report. The [six-stage live-report tour](https://brunnojob.github.io/forgescope/#pipeline-1) reads **actual findings from the bundled fixture**, rather than hard-coded marketing screenshots.

| Source project | ForgeScope capability | Boundary |
| --- | --- | --- |
| [PatchScope](https://github.com/brunnojob/patchscope) | Unified diff review: sensitive changes, privileged workflows, action pinning and test-scope prompts | A subset of PatchScope rules, not full feature parity |
| [CIFuse](https://github.com/brunnojob/cifuse) | CI-log grouping with source locations or log references and counts, plus bounded JS/TS relative-import checks | Not the full CIFuse repair/PR workflow; no automatic fix claims |
| [RepoRelief](https://github.com/brunnojob/reporelief) | README, license, workflow, broken-link, TODO/FIXME and conventional test-name audit | Heuristic maintenance checks, not measured coverage |
| Java/Roslyn impact | Java AST / Roslyn source dependency paths and test candidates | No target build graph, generated-code evaluation or runtime proof |
| [PlanRelay](https://github.com/ineedfoundmyway/planrelay) | Hub plans with line comments, blockers, revision digests and approval history | New C# review workflow; no automatic agent delivery or upstream parity |
| [RevScope](https://github.com/brunnojob/revscope) | File-header triage and a browsable **22-tool** offline catalog with localized descriptions | No packet decoding, decompilation, firmware emulation or binary execution |

To run an investigation on your own checkout, use the [Quick start](#quick-start). The published Pages report uses the synthetic **Java/C# + CI/diff + empty PCAP header** fixture; this allows visitors to verify the steps without uploading code. Outputs are HTML, JSON, SARIF and Markdown. Inspect reports before sharing because paths and original evidence may remain sensitive.

## What is implemented

| Capability | Implementation | Boundary |
| --- | --- | --- |
| Java impact | JDK compiler AST and source symbol bindings, with annotation processing disabled | Isolated source compilation; not the target project's build graph |
| C# impact | Roslyn syntax and semantic models in a .NET worker | No MSBuild evaluation, project analyzers or source generators |
| Review prompts | Java ports of PatchScope rules | Heuristic diff review, not a security audit |
| CI diagnostics | Java ports of CIFuse/DevRescue rules, plus Java, C#, MSBuild, .NET SDK and NuGet diagnostics | Pattern matches and source links, not proof of root cause |
| Maintenance | Java implementation of repository essentials, relative Markdown targets, maintenance markers and conventional test naming | Heuristics; no measured test coverage |
| Analysis guidance | RevScope catalog snapshot and artifact signals | No binary execution, decompiler or firmware extractor |
| Reports and history | Java HTML/JSON/Markdown/SARIF exporters and optional SQLite JDBC history | Reports retain derived evidence; review them before sharing |
| Local interface | C# ASP.NET Core, server-rendered filters, dependency paths, EN/PT-BR/ES, light/dark themes, exports and a local scan form | Binds only to 127.0.0.1; configured repository only; no cloud account |

An import/reference path shows potential impact. A shared file or missing symbol does not independently prove that a change caused a failure. External dependencies absent from the isolated compiler environment produce visible diagnostics rather than invented certainty.

## Quick start

Install **JDK 21**, **.NET 10 SDK** and **Git**, then copy these commands into a terminal:

```sh
git clone https://github.com/brunnojob/forgescope.git
cd forgescope
dotnet build dotnet/ForgeScope.Worker -c Release
dotnet build dotnet/ForgeScope.Workbench -c Release
java tools/Build.java
java -jar build/forgescope.jar examples/sample --changed java/src/shop/Pricing.java --changed csharp/Pricing.cs --diff examples/change.diff --log examples/build.log --csharp-worker dotnet/ForgeScope.Worker/bin/Release/net10.0/ForgeScope.Worker.dll --output .forgescope
```

Open **`.forgescope/index.html`** in your browser to inspect the real locally generated sample report. For explanations, use the [step-by-step tutorial](https://brunnojob.github.io/forgescope/#how-it-works) or the existing six-stage **Start demonstration** tour. GitHub Pages shows sample evidence and does not run a live scan.

## Build and run

Requires a **JDK 21** and **.NET 10 SDK**. Git is required for `--base` and patch validation. The JDK source launcher is sufficient; Maven is optional.

```sh
git clone https://github.com/brunnojob/forgescope.git
cd forgescope

dotnet build dotnet/ForgeScope.Worker -c Release
dotnet build dotnet/ForgeScope.Workbench -c Release

# Optional SQLite dependencies: explicit download with pinned SHA-256 checks
java tools/Dependencies.java
java tools/Build.java test
```

The .NET worker references Roslyn shipped with the SDK. No third-party NuGet packages are needed. The explicit Java dependency step downloads SQLite JDBC and SLF4J from Maven Central into `build/lib`; a normal scan never downloads anything. The Java compiler and report features work without those JARs; `--history` requires them.

Generate the reproducible Java/C# fixture report:

```sh
java -jar build/forgescope.jar examples/sample --changed java/src/shop/Pricing.java --changed csharp/Pricing.cs --diff examples/change.diff --log examples/build.log --csharp-worker dotnet/ForgeScope.Worker/bin/Release/net10.0/ForgeScope.Worker.dll --output .forgescope --fail-on engine-error
```

Open `.forgescope/index.html` directly for a portable, offline report. Use the language links for **Português (Brasil), English or Español**; the entire interface, generated findings, actions, limitations and tour change together. Source paths and identifiers keep their original spelling. Log findings contain a rule title and references. Generated reports omit log excerpts and surrounding text. The selection is encoded in the page URL and works offline. Click **Start demonstration** for a six-step tour with previous, next, close and finish controls. Each tour step also offers language links that retain the current step. For the full local interface:

```sh
dotnet dotnet/ForgeScope.Workbench/bin/Release/net10.0/ForgeScope.Workbench.dll --report .forgescope/report.json --repo examples/sample --jar build/forgescope.jar --worker dotnet/ForgeScope.Worker/bin/Release/net10.0/ForgeScope.Worker.dll
```

Visit **http://127.0.0.1:8765**. Use the GET form to filter findings, select a source file, choose Portuguese/English/Spanish or switch theme. The POST scan form uses a random nonce, checks browser origins and invokes the Java CLI with explicit arguments, without a shell. It can scan only the repository configured at startup. Omit `--repo` and `--jar` for read-only report viewing. To scan the non-Git fixture, clear the Git base field and provide one of its source paths.

GitHub Pages hosts only the static fixture report. It cannot run Java, ASP.NET Core, Roslyn or SQLite. All interactive scans happen locally.

### Your repository

```sh
java -jar build/forgescope.jar /path/to/project --base HEAD~1 --csharp-worker dotnet/ForgeScope.Worker/bin/Release/net10.0/ForgeScope.Worker.dll --output .forgescope
java -jar build/forgescope.jar /path/to/project --changed src/shop/Pricing.java --symbol shop.Pricing.total --output .forgescope
java -jar build/forgescope.jar /path/to/project --baseline previous/report.json --history history.sqlite --output next-report
```

`--base` compares a local commit to tracked working-tree content, including staged changes, relative to the selected directory. It is not a merge-base comparison. Untracked files require `--changed`. External diff/textconv drivers and fsmonitor hooks are disabled. `--diff` accepts a supplied unified patch and is mutually exclusive with `--base`.

Each run writes `report.json`, `report.md`, `report.sarif` and `index.html`. `--fail-on high` returns 1 for high-priority findings; `--fail-on engine-error` returns 2 when a required analyzer fails or is unavailable. C# files without an explicit worker are reported as unavailable. Python files use limited lexical import compatibility and are labeled accordingly.

### Optional Maven build

```sh
mvn package
java -jar target/forgescope-0.3.0.jar /path/to/project --history history.sqlite
```

Maven runs the Java regression checks and produces a shaded JAR with SQLite dependencies. The source-launcher build and CI also verify Java-to-Roslyn integration. No Maven invocation is required when using `tools/Build.java`.

## Validate a reviewed patch

Use a clean, committed **trusted** Git repository. This separate command intentionally executes your explicit test argv before/after applying a supplied patch in a disposable detached worktree:

```sh
java -jar build/forgescope.jar validate /path/to/trusted/project /path/to/reviewed.patch --test-command '["dotnet","test","--no-restore"]' --output validation.json
```

Success requires failing tests before and passing tests after. The original checkout is preserved. The temporary checkout is cleaned between runs. This isolates edits, **not execution privileges**: tests can access files and networks, and process-tree termination is best effort. No log-derived commands, generated repairs or automatic PR publication are used.

## Honest migration boundaries

- Java and C# analysis now resolves symbols through their compiler APIs. Runtime dispatch, reflection, external project references and generated code remain incomplete.
- The former Python AST implementation is preserved in Git history. Version 0.3 offers import-only lexical Python compatibility; it does not claim equivalent Python function/scope analysis. See [migration notes](docs/MIGRATION-0.3.md).
- Ports preserve the investigation workflow, not every upstream implementation detail or byte-identical output. Rule wording and fingerprints can differ across the 0.2/0.3 boundary.
- SQLite retains the existing `runs` table schema. Existing history is not replaced, migrated or deleted. Old JSON reports remain readable by the local workbench.
- Inventory skips symlinks, `.env` names, common generated directories, binary/invalid UTF-8 and files over 512 KB; text scans are capped at 10,000 files / 20 MB. Logs accept 20 files, 2 MB total, 60,000 lines in total and 5,000 groups per engine. Patches accept 2 MB, 500 sections and 60,000 lines. Both require UTF-8 text, with at most 16,384 UTF-16 units per line. The catalog contains 16 CIFuse and 24 DevRescue patterns.
- For a log finding without a matched source path, HTML, Workbench, Hub and Markdown show the log basename, first matching line and total group count. `Log build.log:7 (x2)` means two occurrences with the first at line 7. The Hub uses the combined analysis log. Distinguish local inputs by filename. In JSON v1, `log`, `log_line` and `count` carry these values, `evidence` is the rule title and `locations[].context` is empty. Consult the original log for details.
- For these groups, SARIF includes the reference in the message and in `properties.logName`, `properties.logLine` and `properties.occurrenceCount`. It omits the physical source location. Source-linked results keep their repository URI. Java compiler warning details contain a diagnostic code. C# worker exceptions expose only the exception class.
- Redaction is pattern based and incomplete. Generated reports omit log lines and neighboring text. Names, paths, identifiers, compiler details and imported reports can still be sensitive. No quality, security or accuracy percentage is invented.

## Privacy and trust

Local analysis reads a directory and writes portable files. It uses no remote service. Only enable Git, a trusted worker DLL, SQLite history or patch validation when needed. Use paths without parent components or symlinks. Validation executes your command and can access your machine and network. Use an isolated environment. The GitHub-connected Hub and policy service are separate, networked applications with persistent data. See [security boundaries and permissions](SECURITY.md). These bounded heuristics cannot replace SAST, an audit or the original test results.

## Verify

```sh
dotnet dotnet/ForgeScope.Worker/bin/Release/net10.0/ForgeScope.Worker.dll --self-test
dotnet dotnet/ForgeScope.Workbench/bin/Release/net10.0/ForgeScope.Workbench.dll --self-test
java tools/Build.java test
```

To include cross-runtime protocol checks in the Java test process, set `FORGESCOPE_CSHARP_WORKER` to the built worker DLL. CI does this on Windows and Linux, with JDK 21, .NET 10 and SQLite dependencies. The CI artifacts contain the Java JAR, JDBC libraries, C# worker/workbench outputs and derived reports.

## Credits

Original project references and pinned commits are in [provenance.json](src/main/resources/provenance.json). Original MIT notices are retained in [third_party/licenses](third_party/licenses); dependency notices are in [third_party/README.md](third_party/README.md). PatchScope, CIFuse, RepoRelief, DevRescue and RevScope remain independent repositories.

God first. Build useful things, and make the evidence inspectable.

## GitHub merge policy

The [ForgeScope policy service](policy-service/README.md) reconciles versioned merge rules against GitHub PRs and stores decision evidence in PostgreSQL.
