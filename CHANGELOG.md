# Changelog

All notable changes to this project are documented here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and the project uses [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Changed

- Internal: the two password boxes (text, strength, match, checks) moved out of `MainViewModel` into their own class,
  `PasswordEntryViewModel`. Nothing changes for the user.
- Dependencies: Avalonia 12.2.1 (all five packages together; Dependabot now groups them), xunit.v3 4.0.4, CsCheck 5.0.2
  and gitleaks-action 3 (Node 24) in CI.

## [0.1.0-beta4] - 2026-12-19

A quality release: bug fixes and an internal clean-up, no new features in the apps. Tag `v0.1.0-beta4`, branch
`release/v0.1.0-beta4`; the downloads are the same set as beta3. Files encrypted with an earlier beta use the same format.

### Known issues

- Kaspersky's System Watcher (and possibly other antivirus programs) may keep its own backup copy of the app's temporary
  file, named `.~<NAME>.<8 hex>.SECUREFILE-TMP.tmp`, next to the result. After a decryption such a copy can hold readable
  data. The app cannot prevent or find it; look for it if the folder is shared.
- The macOS and Linux programs are still a preview: no person has used them on a real Mac or Linux desktop yet.

### Added

- The repository is prepared for the public: MIT `LICENSE`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, issue templates,
  a private vulnerability-report route in `SECURITY.md`, and a README for users, developers and reviewers.
- Package metadata in `Directory.Build.props` (MIT licence expression, repository URL).

### Changed

- Every document brought in line with the `v0.1.0-beta3` release and the merged Stage 9.1-9.3 work (README, RELEASING,
  BETA_README, FINAL_GUIDE, plan rows, hand-off).
- Audit refactor, no new features:
  - Presentation and CLI share one copy of the suggested result names, the same-file check, the password checks and
    messages (`OutputPaths`, `PasswordRules`) and the cancel message.
  - `MainViewModel` is split into partial files for the password, the progress and the status texts.
  - The unused `OpenFileCommand` is removed; both windows drop files through `OpenFilesCommand`.
  - The safety-net close decision (fatal error, second error within 5 s) is one `SafetyNetPolicy` used by both apps.
  - The Encrypt and Decrypt tooltips and the focus-after-state table moved from both windows into the ViewModel.
  - Stale comments corrected across Core, Presentation, CLI, Avalonia and WPF.

### Fixed

- Saving a file with a long non-Latin name (for example Chinese or Arabic) failed on Linux and macOS: the temporary
  name could pass the 255-byte limit. It is now cut to fit 255 UTF-8 bytes, never in the middle of an emoji.
- A predictable run that turns round (`4565432`) was counted one character short, so some weak passwords were not
  flagged.
- A file held open by another program showed the generic I/O message on Linux and macOS (error 11 or 35); it now says
  the file is in use.
- WPF: a second unexpected error while the "must close" message was open stacked another message and shutdown.
- WPF: after typing with "Show password" ticked and then unticking it, the next characters went in front of the password
  instead of at the end, unseen behind the dots.
- Command line: after encrypting it said "Your original file was not changed", which some read as "it is protected
  now". It now says the unencrypted original is still there, as the windows do.
- Two key-derivation cancel tests failed now and then under parallel load; they cancel from a thread of their own.
- Tests: about one full run in two failed on a PC with Kaspersky, whose System Watcher leaves backup copies of temp
  files in the test folders. The "nothing left behind" checks now leave out exactly those copies (backlog C4).

### Security

- WPF: "Open folder" started `explorer.exe` by its bare name, which Windows looks for in the current folder and on PATH
  first (CWE-427). It now starts it from the Windows folder.
- WPF: the plain-text password boxes used for "Show password" are emptied while the password is hidden, instead of
  keeping it as a string (review UI-3).

## [0.1.0-beta3] - 2026-11-25

Built from `main` at the Stage 9.1-9.3 merge (`3cfb5b2`); tag `v0.1.0-beta3`, branch `release/v0.1.0-beta3`. The
GitHub pre-release attaches the Windows app, the macOS and Linux windows (preview) and the command line for all
three systems, one `READ-ME-FIRST-<system>.txt` per system and `SHA256SUMS.txt`. beta1 and beta2 stay published.

### Added

- Stage 8: `docs/SUGGESTIONS.md` refreshed for stakeholders: what is built (marked amber where only CI has run it) and 36
  new suggestions with priority, effort and their backlog item. Backlog C8 and C17 updated to what Stage 7 already did;
  C22 (no mutation testing on the CLI) added.
- Stage 9.0 hand-off: every open review and backlog item triaged against the code (plan row 9.0, `docs/NEXT_STEP_PROMPT.md`).
- Stage 9.0: the drop zone reads "Drop a file here or Browse…" and is highlighted while a file is dragged over it (#17, #31).
- Stage 9.0: the file card has a tooltip with the full name, folder, last-modified time and exact size (#16, #33).
- Stage 9.0: architecture rule that the command line references no UI or network assemblies (B5); deterministic tests of
  the temp-file delete retry (C15) and of the progress throttle's 100 ms boundary through an injected `TimeProvider` (C18).
- Stage 9.1: CLI `--` ends the options (a file may start with `-`); `encrypt --help` shows help; the WPF status line is
  announced to screen readers when it changes.
- Stage 9.1: Stryker configs for Presentation and the CLI's pure logic; both now at 100 % (`docs/QUALITY_REPORT.md` §9.1).
- Stage 9.1: CI runs the WPF FlaUI end-to-end tests; every job has a 30-minute timeout.
- Stage 9.2: `docs/FINAL_GUIDE.md`, the full explanation of design, format, threat model, ADRs and tests.
- Stage 9.3: `docs/SecureFile_TeamLead.pptx`, the Team Lead presentation with Q&A notes and a v2 roadmap.

### Security

- Stage 9.0: the same-file check follows folder and file links and ignores case and Unicode normalisation, so on Linux and
  macOS an alias of the input can no longer make the final rename replace it (C14).
- Stage 9.0: a decrypted file on Windows gets an owner-only ACL instead of the folder's (C16).
- Stage 9.0: the error log no longer holds folder or file names, and expected failures (wrong password, tampered file)
  are logged without a stack trace (#29).
- Stage 9.1: the CLI and the ViewModel use the same link-aware same-file check as Core, so an output that is the input
  through a folder link is refused instead of crashing or replacing it.
- Stage 9.1: an input that grows past its stated length (a device such as `/dev/zero`) stops with an error instead of
  filling the disk.
- Stage 9.1: `--password-stdin` is refused when nothing is piped in, so the password is never typed visibly.
- Stage 9.1: look-alike common passwords with trailing digits or symbols (`P@ssw0rd2024`) are rated Weak.

### Fixed

- Stage 9.0: no undo history in the visible password boxes, and Show password resets for each new file (#24); Alt+P and
  Alt+N reach the visible boxes (#9); a dropped folder says it is a folder, several dropped files say only the first is
  used, no copy cursor while busy (#12); Enter in the first password box moves to Confirm, Cancel has the focus while
  working, and the focus returns after a cancel (#11, #30, #7); the safety-net dialogs name the log file and have the
  main window as owner (#15); the success message names the folder and says the unencrypted original is still there (#25).
- Stage 9.0 (user feedback): a weak password is shown in amber, not red (red now means only "blocks", too short), and the
  status line says "The password is weak. You can still choose Encrypt file…" instead of a plain "Ready".
- Stage 9.1: a second Ctrl+C ends the CLI; a failure message after a progress line starts on its own line; a repeated
  `-o` or an option as the output name is refused.
- Stage 9.1: the inputs and actions are locked while the Open dialog is open too, not only the Save dialog; closing the
  WPF window just as an operation ends no longer asks twice; the Open button is re-checked with the others.
- Stage 9.1: the pre-push hook refuses a push with uncommitted changes; the Core coverage gate measures Core's own tests.
- WPF (user report): typing in a hidden password box no longer jumps to the start. Every keystroke rewrote the box
  being typed in, which moved its caret to the start, so after leaving the box and clicking back, new characters went in
  front ("hello", then "asd", gave "asdhello"). Present since `0.1.0-beta1`; the Avalonia window and the CLI were not
  affected. New FlaUI regression test.

### Changed

- Documents brought in line with the published `v0.1.0-beta2` (README, RELEASING, CLI_README, BETA_README, SUGGESTIONS,
  plan row 7.4, backlog C8): the macOS and Linux windows were released as a **preview** for testers. The `0.1.0-beta2`
  section below, written on the release branch, is now on `main` too.
- Stage 9.0: `docs/CLI_README.md` warns that Windows PowerShell 5.1 pipes non-ASCII passwords as `?` (C17); plan §11.1
  and `docs/TESTPLAN.md` describe the app as built (B6).

## [0.1.0-beta2] - 2026-11-25

Released for Windows (app and command line, x64), with the macOS and Linux windows attached as a **preview for testers**
(they pass the automated tests on macOS and Ubuntu but had not been run on a real Mac or Linux desktop). Not attached:
win-arm64 and the macOS/Linux command lines (built, never run). This section also covers `0.1.0-beta1` (2026-11-24,
Windows app only), which was cut before the changelog had release sections.

### Added

- Stage 7 (macOS and Linux window, bonus): `src/SecureFile.Avalonia` reuses `MainViewModel` with native Open/Save dialogs
  (`StorageProvider`), the system launcher for "Open folder", and a password box that blocks Copy/Cut even while shown.
  Headless end-to-end tests (`tests/SecureFile.Avalonia.Tests`) run the real window on Windows, Ubuntu and macOS.
- Step 7.3: CI encrypts a 3 MB sample with the CLI on Windows, Ubuntu and macOS, and every system decrypts all of them
  (`scripts/cross-os-golden.ps1`). Ubuntu and macOS also build and test the Avalonia window.
- Step 7.4: `scripts/publish-desktop.ps1` builds trimmed `SecureFile-<v>-<label>-<rid>.tar.gz` for linux-x64, linux-arm64,
  osx-arm64 and osx-x64 (macOS as `SecureFile.app`) with `docs/DESKTOP_README.md`. **Not run on a real Mac or Linux
  desktop yet**; macOS and Linux releases stay held back (`docs/RELEASING.md`).
- Step 7.5: size comparison in `docs/QUALITY_REPORT.md`: WPF win-x64 133.6 MB versus Avalonia trimmed 38.3 MB (zips 58.1
  versus 16.4 MB). Native AOT not measured (no native linker installed).
- ADR-16: the dialog and folder-opener interfaces are asynchronous.

### Fixed

- Stage 7 review: while the Save dialog is open the password, file and actions are locked, and the operation uses the
  password checked before the dialog (a non-blocking Linux dialog could otherwise let a changed password through).
- Stage 7 review: `securefile --password-stdin` reads piped input as UTF-8 on every system; on Windows it used the
  console code page, so a non-ASCII password gave a different key than on Linux or macOS.

- `.gitguardian.yaml`: GitGuardian flagged the made-up passwords in `PasswordPatternsTests.cs` as "Generic Password"; that one
  test file is now ignored by path (all detectors stay on). The old incidents are dismissed on the GitGuardian dashboard as "test credential".
- Stage 6 (publishing), step 6.1: `scripts/publish-beta.ps1` and `scripts/publish-cli.ps1` also build `win-arm64`
  (cross-compiled on x64; PE header checked as ARM64; **never run**, there is no ARM machine here). Sizes of this
  build: WPF zip x64 56.2 MB / arm64 52.0 MB (exe 133.6 / 144.0 MB); CLI zip 5.6 / 5.5 MB (exe 12.6 / 13.0 MB).
  `publish-beta.ps1` now writes a `SHA256SUMS.txt` next to the zips.
- Step 6.2: `scripts/sandbox-test.wsb` (read-only mapped folder, no network) and `docs/SANDBOX_TEST.md` (setup and click
  list). **Not run**: Windows Sandbox is not enabled on the development PC (needs admin and a reboot); waiting for the user.
- Step 6.3: `docs/adr/0015-installer-and-code-signing.md` compares zip, MSIX, Inno/WiX and the signing options; proposes
  zip + SHA-256, no installer, Azure Artifact Signing for a public release. Status **Proposed**: the user decides.
- Step 6.4: user-facing `README.md` (what it is, which download, verify the SHA-256, SmartScreen note, limits, forgotten
  password = lost). Screenshots are **not included**: `docs/SCREENSHOTS_NEEDED.md` lists them for the author to supply.
- Step 6.5: `docs/RELEASING.md` has the release-candidate procedure (nothing is published or uploaded without asking). CLI
  archives are now named `securefile-cli-<v>-<label>-<rid>` so they cannot clash with the window's `SecureFile-...` zip on
  GitHub (asset names are case-insensitive).
- Stage 5 quality work: BenchmarkDotNet suite (`benchmarks/SecureFile.Benchmarks`, `scripts/run-benchmarks.ps1`),
  `scripts/measure-startup.ps1` and `scripts/measure-memory.ps1`, `docs/QUALITY_REPORT.md` with the raw numbers under
  `docs/quality/`, and `docs/THREAT_MODEL.md` (STRIDE, 20 threats) with the independent security review; `SECURITY.md`
  lists the known limits.
- Strength check reads look-alike characters (`P@ssw0rd`, `l3tmein`) as letters.
- Vertical slice: a first working Windows app window (Browse, password, Encrypt, Decrypt, progress, status text) that
  encrypts and decrypts a real file; `ErrorMessageProvider` turns each expected error into a fixed plain message
  (ADR-13 Layer 2); `MainViewModel` logs and shows them; the WPF app adds a local error log
  (`%LOCALAPPDATA%\SecureFile\logs\securefile.log`) and global safety nets (ADR-13 Layer 3).
- Main window (Steps 3.2–3.5): layout following the UX flow; Fluent theme that follows Windows light/dark; drop a
  file on the window; Ctrl+O to browse and Enter in the password box to encrypt or decrypt; progress with speed and
  time left; Cancel (Esc) that leaves no output file; "Open folder" after success; inputs locked while working.
- App icon (padlock) for the executable and both windows, and an About dialog (button or F1) that shows the version
  read from the assembly (`0.1.0`).
- Integration tests on real files (Step 4.1): overwrite replaces atomically, locked source, source deleted after
  selection, wrong password, plain text given to Decrypt, double encryption, and a committed golden `.enc` file that
  must always decrypt (protects the file format).
- Opt-in large-file round trip (Step 4.2, `scripts/large-file-check.ps1`): 1 GiB passes with a 46 MB peak working
  set; the 4.5 GiB case is still to be run on a machine whose antivirus does not stop the test program.
- Manual test script (`docs/TESTPLAN.md`, Step 4.3) and usability-check protocol with SUS form
  (`docs/USABILITY.md`, Step 4.4); both still have to be run by people.
- The pre-push hook now also refuses pushes straight to main, branch deletions and force-pushes (a local stand-in for
  branch protection, which GitHub does not enforce on private repositories without a paid plan).
- UI tests with FlaUI (`tests/SecureFile.Wpf.UiTests`): the real app encrypts and decrypts a file, shows the friendly
  wrong-password message, every control has an accessible name, and the About dialog opens with F1. They run only
  with `SECUREFILE_UI_TESTS=1`. Accessibility Insights automated checks on the window: 0 failures.
- The wrong-password message now suggests checking Caps Lock, the keyboard language and spaces.
- First integration test: the ViewModel with the real encryption service encrypts then decrypts a file; bytes equal.
- File details for the selected file: name, extension, size in bytes, full path and last change time (UTC)
  (`FileDetails`, `IFileDetailsReader`, `FileDetailsReader`).
- `FileSizeFormatter`: human-readable sizes (`1.5 MB`) with binary units and culture-aware decimals.
- Quality gate: `scripts/verify.ps1` (format, build, tests, Core coverage limits, vulnerable packages, secrets,
  forbidden code patterns, AI-attribution check) and Git hooks (`commit-msg`, `pre-push`) in `.githooks/`.
- Code-metric limits enforced by the build: cyclomatic complexity ≤ 10 (CA1502), Maintainability Index ≥ 60 (CA1505).
- Architecture tests for the layer rule (Core and Presentation free of UI dependencies; Core classes sealed).
- Exception-handling strategy ADR-13 (Core throws, ViewModel handles expected errors, global safety nets).
- Review Board process (PROJECT_PLAN §1.8), design/algorithm standards (§1.9), engineering-principles checklist
  (§1.10: SOLID, DRY, KISS, YAGNI, OOP, patterns, DSA, system design, SDLC) and ADR-14 (organise code by feature).
- CI runs the full quality gate on Windows, a gitleaks secrets scan over the whole history, and pins every action
  to a commit SHA without keeping the token on disk.
- `docs/REFERENCES.md`: every source used and what it was used for.
- Encrypted file format version 1 (`EncryptedFileFormat`): the 41-byte header layout, the `SFEN` signature check
  (`HasSignature`), the accepted iteration range (100,000–10,000,000) and the file-length check.
- `EncryptedFileHeader` (internal): creates headers with a fresh cryptographic random salt and IV, writes them as
  fixed little-endian bytes and reads them back with full validation of untrusted input.
- Error model: `SecureFileException` (base) and `InvalidEncryptedFileException` with a `Reason`
  (not an encrypted file / newer version / damaged), so the app can tell the user what to do.
- Tests with golden bytes, boundary values, property-based round trips and fuzzing (random input never causes an
  undocumented exception).
- Key derivation (`KeyDerivation`, internal): the password is normalised (NFC) and UTF-8 encoded, strengthened with
  PBKDF2-HMAC-SHA256 (600,000 iterations for new files) and split with HKDF-Expand into separate encryption and
  authentication keys. Temporary copies are pinned and wiped.
- `FileKeys` (internal): holds the two keys and overwrites them with zeros when disposed.
- Known-answer tests from RFC 7914 and RFC 5869, plus independently computed golden keys (accents, Arabic, emoji).
- `AesCbc` (internal): creates the AES-256-CBC/PKCS7 encryptor and decryptor for a file's key and IV, with both
  lengths checked; verified against NIST SP 800-38A F.2.5/F.2.6 and OpenSSL.

- File encryption (`IFileEncryptionService`, `FileEncryptionService.EncryptAsync`): streams any file size in 1 MiB
  chunks through AES-256-CBC and an HMAC-SHA256 over header and ciphertext, derives the keys off the UI thread,
  reports whole-percent progress, supports cancel, and never leaves a partial output file.
- `AtomicFileWriter` (internal): writes through a temp file in the destination folder, flushes it to the disk and
  moves it into place; deletes the temp file on any error or cancel.
- `PercentageProgress` (internal): turns processed bytes into at most 101 whole-percent reports.
- Tests: golden file computed with Python and OpenSSL, chunked output equal to a one-call reference at block and
  chunk boundaries, a stream that returns short reads, progress, cancel and failure cleanup.
- File decryption (`FileEncryptionService.DecryptAsync`, on `IFileEncryptionService`): checks the header and length
  before any work, streams the ciphertext through the HMAC and AES in one pass to a temp file that is hidden on
  Windows, compares the tag in constant time and finishes the last block only after it matched; wrong password,
  tampering, truncation and cancel leave no output and no temp file.
- `AuthenticationFailedException`: wrong password, or the file was changed or damaged.
- `AtomicFileWriter` protects sensitive temp files (decryption): hidden on Windows, owner-only (0600) on Linux and
  macOS, and emptied before the delete when anything fails, so a failed delete leaves no plaintext.
- `docs/NEXT_STEP_PROMPT.md`: a ready-to-paste prompt for starting the next step in a new chat.
- `stryker-config.json`: mutation testing ignores `ConfigureAwait` arguments (no test can observe them).
- `SECURITY.md`: how to report a vulnerability privately, and what is in scope.
- Presentation service interfaces: `IFileDialogService` (native Open/Save dialogs; Save confirms replacing) and
  `IErrorLog` (local technical log, never throws).
- `MainViewModel` with one `MainViewState` (no file → working → file selected → succeeded / failed) and a Browse
  command that reads the file details off the UI thread and shows name, extension and size.
- Encrypt and Decrypt commands: enabled only with a file, a password and no running operation; the Save dialog
  suggests `name.ext.enc` / the name without `.enc`; choosing the input itself as output is refused with a message.

### Changed

- Stage 7: `IFileDialogService` and `IFolderOpener` return tasks (ADR-16); `FileErrorLog` moved from the WPF project to
  Presentation so both windows share it. The "folder couldn't be opened" hint now says "file manager".
- Stage 7: `.tar.gz` archives (CLI and desktop) are written with .NET's tar writer, so the program keeps its executable flag.
- Progress on screen is updated at most 10 times per second (it was about 70 per second for a 100 MB file); the time
  left is shown as "2 h 5 min" from one hour on.
- Cancelling the Save dialog clears an old error message; a bad drop or Browse keeps the previous good file.
- The command-line program refuses a folder or an invalid name as `--output` with a plain message instead of crashing.
- Mutation score of Core is 100 % (new killing tests; 7 equivalent or untestable mutants disabled with written reasons).
- Found in the manual test run (Step 4.3): after a successful Encrypt or Decrypt the chosen file and the password are
  cleared (the result message and "Open folder" stay); the result is a green banner and an error a red one; the Save
  dialog's "Save as type" lists the file type and all files; a "Show password" check box reveals the typed password;
  the "if you forget this password" warning
  is shown only when a password is being chosen (an encrypted file shows "enter the password that was used" instead);
  Encrypt is greyed out for an encrypted file and Decrypt for a normal one; "encrypted" is decided by the file's
  content (its SecureFile signature), so a renamed encrypted file is still recognised.
- The "if you forget this password" note is an amber caution box with a warning symbol and bold text while a password is
  being chosen (not red: red is for errors).
- Password rules when encrypting: at least 8 characters, a confirmation box that must match, an advisory strength bar and
  text (`PasswordStrengthEvaluator`, plan Step 1.8), and a Caps Lock warning. Decrypting applies no rules and shows no
  confirmation box. No symbol/digit rules on purpose.
- The window height now follows its content: it grows when text appears (match line, messages, the confirm box) and
  shrinks when it goes away, up to the screen height, after which it scrolls.
- The line under the buttons is a live "next step": it follows the typed password and confirmation (for example "The two
  passwords are not the same yet." or "Ready. Choose Encrypt file."), and typing clears an old error.
- Friends build: `scripts/publish-beta.ps1` makes a self-contained single-file `win-x64` zip of the Windows app with
  `docs/BETA_README.md` and a SHA-256 file (`artifacts/beta/`, not committed); the README has safety notes, a one-minute
  try-out, a "Which computers" table and feedback questions.
- `docs/SUGGESTIONS.md`: why there is one versioned encryption design (not user-chosen, not random), rules for any AI
  feature, and a roadmap by area with priority and effort.
- Command-line version `securefile` (plan Step 7.6, `src/SecureFile.Cli`): `encrypt` and `decrypt` with a hidden password
  prompt (asked twice when encrypting), `--output`, `--force`, `--password-stdin` for scripts (no `--password` on purpose,
  it would stay in the shell history), a progress line on a terminal, Ctrl+C cancels with no leftover file, exit codes
  0, 1, 2 and 130. Same engine, password rules and messages as the Windows app, so files are interchangeable between
  systems. `scripts/publish-cli.ps1` builds self-contained, trimmed single-file archives (about 6 MB each) for win-x64,
  linux-x64, linux-arm64, osx-arm64 and osx-x64 with a `SHA256SUMS.txt`; `docs/CLI_README.md` ships inside each.
  Tests: `SecureFile.Cli.Tests` (39), also in the Ubuntu/macOS CI job.
- Deleting a temp file after a failed or cancelled run is now tried up to 5 times with short pauses (about 0.4 s in all, failure path only), because a virus scanner may hold the just-closed file for a moment (tested).
- Everything found by the independent review that is not fixed is kept in `docs/REVIEW_BACKLOG.md` (working list, with a suggested order and later findings) and `docs/REVIEW_REPORT_2026-11-24.md` (the full report with evidence and a status per item); plan Step 5.6 covers the burn-down.
- Release `v0.1.0-beta1` (GitHub pre-release) contains the **Windows app only**; the command-line archives for Linux and macOS are not
  released until the Avalonia windows exist (plan Steps 7.1 and 7.2). `docs/RELEASING.md` has the process and the history.
- Review pass (product owner and tester review, see `docs/REVIEW_BACKLOG.md`): typed passwords no longer stay on screen after a  success with Show password on; closing the window during an operation asks first and cancels cleanly; the strength check  rates repeats, runs (`abcdefgh`, `12345678`) and common words (`Password1234`) as Weak; the confirm line prompts when empty,  and a mismatch is red; Cancel is a neutral message (no red banner, nothing logged); old progress text is cleared; a failed  Open folder keeps the success message; a `.enc` file with a damaged start explains itself and still allows Decrypt; focus  moves sensibly (Browse at start, password after a failure, Open folder after success); mnemonic Co_nfirm.
- The confirm box, strength bar and the password warning appear only once a normal file is chosen (not with no file, not
  for an encrypted file); the strength and match texts are coloured to match their meaning; a visible password cannot be
  copied or cut (paste still works).
- Encrypt (and Enter) stay disabled until the password has at least 8 characters and matches its confirmation; the
  Encrypt/Decrypt tooltips appear only while the button is off because of the chosen file.
- Decryption reports invalid padding after a valid tag (only possible for a file another program wrote) as
  `InvalidEncryptedFileException(Damaged)` with the original `CryptographicException` inside, so callers handle one
  documented type (Step 1.7). New constructor `InvalidEncryptedFileException(message, reason, innerException)`.
- A password with invalid Unicode (a lone surrogate) is now refused when `EncryptAsync`/`DecryptAsync` is called, like
  every other invalid argument, instead of when the task is awaited.
- ADR-13 has a failure map: every failure in the test catalog, its exception, its message and its test.
- Test code is exempt from the "async methods end in Async" naming rule (test names follow
  `Method_Condition_Result`).
- CI also runs on every push to `feature/**` branches (Ubuntu only there; macOS runs for pull requests, `main` and
  manual runs); the gitleaks scan allows only the published NIST test key.
- File details of a symbolic link now report the size and change time of the file it points to (Windows reported
  0 bytes); a link to a missing file is reported as not found.
- File sizes below 1 KB use the culture's thousands separator (`1,023 bytes`).
- Architecture tests check referenced assemblies (UI frameworks, network) instead of namespace prefixes.
- ADR-06 revised: file data is processed with our own `TransformBlock` loop instead of a decrypting `CryptoStream`,
  so padding is only checked after the authentication tag matches.
- Quality gate: multi-line pattern checks without comments, fail-closed coverage and git-grep handling, JSON-based
  vulnerability audit, broader secret patterns; commit-msg hook checks the whole first line and allows `fixup!`.
- Solution `SecureFile.slnx` with projects `SecureFile.Core`, `SecureFile.Presentation`, `SecureFile.Wpf`
  and test projects for core, presentation, integration and architecture tests.
- `SecureFile.CrossPlatform.slnf` solution filter for building on macOS and Linux.
- Shared build settings (`Directory.Build.props`): nullable, all .NET analyzers, warnings as errors,
  XML documentation, deterministic builds, NuGet vulnerability audit.
- Central package management (`Directory.Packages.props`).
- Code style rules (`.editorconfig`) and Git file handling rules (`.gitattributes`).
- SDK pin (`global.json`, .NET 10.0.404) and local tools (`dotnet-tools.json`): Stryker.NET,
  ReportGenerator, dotnet-counters, dotnet-trace, dotnet-gcdump.
- WPF app manifest: per-monitor DPI awareness and long-path support.
- GitHub Actions CI (Windows full build; Ubuntu and macOS core build), Dependabot, pull request template.
- Documentation: README, project plan, learning log, ADR index.
