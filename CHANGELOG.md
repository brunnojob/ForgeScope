# Changelog

## Unreleased

- Distinguish findings without a source file by log basename, first matching line and total count in HTML, Workbench, Hub and Markdown. SARIF adds logName, logLine and occurrenceCount properties and a message reference for these findings.

- Pin workflow actions, scope publishing permissions and fix the PostgreSQL service port expression.
- Reject ambiguous paths and excessive text input. Keep log excerpts out of new findings while preserving schema and finding IDs.
- Bound GitHub responses and remove service credentials from analyzer processes. Restrict portable report content and Markdown formatting.
