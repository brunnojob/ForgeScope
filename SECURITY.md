# Security

Normal scans parse/analyze source but do not execute it. Java uses an isolated compiler classpath with annotation processors disabled. Roslyn runs against framework metadata without project MSBuild, analyzers or source generators. Only an explicitly supplied worker DLL is launched. Use the trusted worker from this repository.

The ASP.NET Core workbench binds only to 127.0.0.1. It checks Host, validates Origin and a random nonce for scan POSTs, fixes the scan repository at startup, and passes arguments without a shell. It is not intended to be exposed on a network or placed behind a public proxy.

Patch validation intentionally executes explicit user-supplied commands on trusted projects. Temporary worktrees isolate edits, not machine/network privileges. Process-tree termination is best effort. No log-derived commands are run.

Inventory skips symlinks, common generated directories and `.env` names. This is not a complete secrets policy. Reports contain filenames, compiler diagnostics and evidence. Pattern-based redaction is incomplete; review all exports before sharing. The local CLI does not upload reports. The optional Hub uses OAuth, cookies, PostgreSQL, explicit uploads and GitHub APIs. The policy service reads base policies and can publish checks. See docs/HUB.md and policy-service/README.md for retention and permissions.

Use GitHub private vulnerability reporting when available. Do not attach secrets to public issues.

## Supported versions and reporting

Security fixes target the current development branch. Earlier releases have no documented support window. Confirm private vulnerability reporting before sharing evidence. Fallback private contact [INSERIR_CONTATO].

## Trust and permissions

Treat external repositories, archives, PRs and logs as untrusted data. Protect runner credentials and the integrity of the merge decision. Use a trusted Git installation, repository metadata, analyzer binaries and output directory. Review filenames, paths and metadata before export. The portable HTML has no scripts or application storage. The local workbench reads reports on disk. Clearing the browser cannot erase those files, SQLite history or Hub data.

| Mode | Minimum GitHub workflow permissions |
| --- | --- |
| Local scan with a directory already available | None |
| CI checkout, tests and Pages build | contents read |
| Pages deployment | pages write and id-token write |
| Container publication | contents read and packages write |
| Policy service GitHub App | Checks read/write, Contents, Pull requests and Actions read |

There is no composite Action. Use a separate low-privilege job for untrusted inputs and never grant write tokens to validation commands. History and validation outputs are explicit. Baseline JSON is limited to 20 MB and nesting depth 100. The policy client rejects responses over 8 MB and individual job logs over 120 KB.
