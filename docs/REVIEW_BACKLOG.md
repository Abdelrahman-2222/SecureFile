# Backlog: everything found and not yet fixed

The one place to look when there is time to fix things. Detail, steps to reproduce and evidence for the 39 review items are
in [REVIEW_REPORT_2026-11-24.md](REVIEW_REPORT_2026-11-24.md) (numbers below are the report's own). Items found later are
listed in section C. When something is fixed, change its line here (and its status in the report), add a test where one
makes sense, and record it in the CHANGELOG.

The plan has a step for this: **5.6, "Burn down this backlog, then re-run an independent review"**.

## A. Fixed in Stage 4 (kept for the record)

1 Show password left the typed password on screen · 3 strength meter called repeats, runs and common words "Strong" · 4 no
reason when Encrypt is disabled · 5 `.enc` file with a damaged start · 10 Cancel shown as a failure and logged · 13 stale
progress text · 14 Open folder failure replaced the success message · test gaps for cancel, Open folder, strength · the
TESTPLAN rows that could no longer be done · CHANGELOG contradictions.

## A2. Fixed in Stage 5 (Step 5.6)

- **20** Cancelling the Save dialog left an old red message (test `Encrypt_SaveDialogCancelledAfterAFailure_ClearsTheOldErrorMessage`).
- **12 (part)** A bad drop or Browse no longer clears the previous good selection (tests `OpenFile_BadDropAfterAGoodFile_KeepsThePreviousSelection`, `Browse_FileChosenAfterAFailure_...`).
- **C3 (part)** Look-alike characters (`@ 4 3 1 0 $ 5 7`) are read as letters in the common-word check (tests `IsPredictable_LookAlikeCharactersReadAsLetters_IsRecognised`, `..._DisguisedWordWithOtherLettersAdded_IsNotRecognised`).
- **22 (part)** Remaining time over one hour reads "2 h 5 min" instead of "125 min 5 s" (tests `Format_MoreThanOneHourLeft_...`, `Format_ExactlyOneHourLeft_...`, culture and 99 % cases).
- **B5, part** VM tests added: progress cleared after a failure, a bad drop keeping the old selection, Esc/Cancel with no operation, a file chosen after a failure, passwords surviving a file change; the misnamed `RunPrimary_...` test renamed.

## B. Open: from the review (grouped; do in this order)

### B1. Do first: small, visible, low risk
- **9** **DONE (Stage 9.0):** the `_Password` and `Co_nfirm` labels now target the visible boxes while "Show password" is on (WPF; Avalonia has one box per field). The F clash was fixed earlier.
- **12 (rest)** **DONE (Stage 9.0):** a dropped folder says "This is a folder" (PathIsFolderException); several dropped files use the first and say so (OpenFilesCommand); no copy cursor while busy. Open: only the dashed zone is a drop target.
- **17 / 31** **DONE (Stage 9.0):** the drop zone reads "Drop a file here or Browse…", gets an accent border while a file is dragged over it, and the first-run status line adds information instead of repeating the drop zone (WPF and Avalonia).
- **16 / 33** **DONE (Stage 9.0):** the file card has a tooltip with the full name, folder, last-modified time and exact size (`FileCardToolTip`, WPF and Avalonia). Open: the card line itself still cuts a long name (and a mixed-direction name may reorder).
- **8 / 11 / 30** **11 and 30 DONE (Stage 9.0):** Enter in the first box moves to Confirm while a new password still needs it (`EnterMovesToConfirm`, WPF and Avalonia). Open (8): the Show-password toggle moves focus off the checkbox; newline-paste difference between box types.
- **7** **DONE (Stage 9.0):** Cancel takes the focus while an operation runs (so Esc and Space both cancel); after a cancelled operation or a cancelled Save dialog the focus returns to the password box (WPF and Avalonia).
- **15** **DONE (Stage 9.0):** both safety-net dialogs name the log file (`SafetyNetMessages`, `FileErrorLog.LogFilePath`); in WPF they are owned by the main window (Avalonia already was).
- **5 (rest)** The Save suggestion for a damaged `x.enc` becomes `x.enc.enc`.

### B2. Wording and small behaviour
- **18** The 8-character rule and the 1,024 limit count UTF-16 units (4 emoji pass; a long paste is cut silently, possibly at a surrogate).
- **19** Save dialog: "choose a different name" comes only after Windows asks about replacing; Decrypt of `x.enc` suggests an extensionless name;
  `.lnk` differs between Browse and drop; the Open dialog has no filter; the read-only-target message does not name the file.
- **21** File facts (size, encrypted or not) are read once when the file is chosen.
- **22 (rest)** Progress text: estimate includes key derivation, "0.0 MB/s", mixed culture formats, whole-percent steps.
- **24** **DONE (Stage 9.0):** Show password is unticked for each new file, and the visible boxes keep no undo history (WPF `UndoLimit=0`, Avalonia `IsUndoEnabled=False`). Open: no clipboard clearing (with 38).
- **25** **DONE (Stage 9.0):** the success text names the folder and, after encryption, says the unencrypted original is still there (`SuccessMessage`, shared by WPF and Avalonia). The CLI keeps its own shorter line.
- **28** USABILITY.md says "lock/unlock"; "Wrong password," is blunt; one vague message covers a deleted file, a folder and a broken link.
- **29** **DONE (Stage 9.0):** the log replaces every path by `<path>` and writes no stack trace for an expected failure (`LogEntryFormatter`, `IErrorLog.WriteExpected`); crashes keep theirs. Open: it still rotates once (`.1`).
- **36 / 37 / 38** Single-instance warning; offer to delete or secure the original after encryption; clear the clipboard after a manager paste.

### B3. Accessibility and layout (need a person with a screen reader and different displays)
- **23** Caps Lock warning may linger after Tab, is not announced, and grows the window.
- **26** Window sizing: manual resize stops auto-height; small screens at 150-200 % scaling; secondary monitors; growing below the taskbar.
- **27** Live-region announcements of success and error, the strength bar value, high-contrast check, tooltip reasons for keyboard users (**32**).

### B4. Needs a decision or a bigger change
- **6 / 34** A wrong password on a huge file is reported only at the end; no free-disk-space check. Options: format v2 with a key-check
  value (see `docs/SUGGESTIONS.md`), or a note before starting and a space check.
- **2 (rest)** Crash, power loss, Windows logoff or the safety-net shutdown can still leave a `.~*.securefile-tmp` file; there is no startup
  sweep because temp files sit next to arbitrary targets. Idea: remember the output folder in the local log and offer a clean-up on the next start.
- **35** Cancelling "Reading the file details…" on a stalled network drive (the read is not cancellable).

### B5. Test gaps still open
- Window code-behind (password sync, Caps Lock, drop handler, closing) has no unit test; add a FlaUI case with Show password ticked and one for
  close-during-operation, or extract the sync into a testable class.
- VM: (done in Step 5.6, see A2)
  operation; a file chosen after a failure; passwords surviving a file change. `RunPrimary_ChoosesTheOperationFromTheFileName` is misnamed.
- (`ProgressTextFormatter` tests done in Step 5.6.) Open: the Save filter (`BuildSaveFilter`). Close during an operation.
- **DONE (Stage 9.0):** `Cli_DoesNotReferenceUserInterfaceOrNetworkAssemblies` in `SecureFile.Architecture.Tests` covers the Cli project.

### B6. Documents still out of line
- **DONE (Stage 9.0):** PROJECT_PLAN §11.1 now describes the app as built (no mode switch, no "Change…" button; the drop wording and the file-card tooltip were built); `FileErrorLog.LogFilePath` is shown by the safety-net dialogs, as its remarks say.
- **DONE (Stage 9.0):** TESTPLAN has rows for Alt mnemonics (B8), focus while working and after a cancelled Save (B9), Esc with no operation (B10), a dropped folder and several files (E2, E3), the drag highlight (E5), the file-card tooltip (E6) and a log without paths (H2); section I now comes before J.

## C. Open: found after the review

| # | Item | Why it matters |
|---|---|---|
| C1 | **MEASURED (Step 5.2), decision open:** Windows app is 134 MB self-contained; `EnableCompressionInSingleFile` gives 65 MB but about 0.2 s slower start (707 to 908 ms median) | Release defaults unchanged; the user decides size versus start time; a framework-dependent build (small, needs the .NET 10 Desktop Runtime) is the other option |
| C2 | Linux and macOS command-line binaries were built but **never run** on those systems; the interactive password prompt (`Console.ReadKey`, Ctrl+C as input) is untested on every OS, and Backspace removes one UTF-16 unit | Real keyboards and Unix terminals behave differently; first user feedback may find bugs |
| C3 | **PARTLY FIXED (Step 5.6):** look-alike letters (`P@ssw0rd`, `l3tmein`) are now read as letters. Open: about 80 English words and no Arabic list; few keyboard rows; the 50 % run rule is a guess; a word with other letters added is not caught | Advice only; a larger list is a data task (see `docs/SUGGESTIONS.md`) |
| C4 | **FIXED (2026-12-15, audit branch):** Kaspersky's System Watcher creates backup copies of temp files in test folders (`.~OUTPUT.*.SECUREFILE-TMP.tmp`, upper case), so about 1 full test run in 2 failed here with a different "…LeavesNothing" test. Its reports show it also flagged the integration tests as malicious on 2026-11-24 (encrypting many files looks like ransomware) | The folder exclusion did not help (System Watcher judges by behaviour, not by folder). The tests now leave out exactly that name shape (`tests/Shared/AntivirusBackupCopies.cs`) and retry the folder delete; a test proves the app's own temp name is never left out. Antivirus protection stays fully on |
| C5 | The 4.5 GiB large-file run (T-27) is blocked: the antivirus kills the test program | Only 1 GiB is measured (96 / 100 MB/s, 46 MB peak) |
| C6 | `docs/TESTPLAN.md` (A to J) has not been run by a person on the current build; the usability check with friends (`docs/USABILITY.md`) has not happened | Plan Steps 4.3 and 4.4 |
| C7 | Programs are not code-signed or notarized | SmartScreen and Gatekeeper warnings; plan Step 6.3 |
| C8 | **Built (Stage 7):** macOS and Linux have an Avalonia window, tested headless in CI; not yet run on a real Mac or Linux desktop | Attached to every release since `v0.1.0-beta2` (with the macOS/Linux command line since `v0.1.0-beta3`) as a **preview for testers**; the label stays until the real-system check (C21, plan 7.4) |
| C9 | GitHub branch and tag protection is unavailable on a private free repository | **Done 2026-11-25:** repository public; rulesets protect `main` (PR + CI checks), `release/**` and `v*` tags (no delete or move); see `docs/RELEASING.md` |
| C10 | **DONE (Step 5.3):** Presentation coverage measured: 95.8 % lines, about 91 % branches (target >= 85 %) | See `docs/QUALITY_REPORT.md` |
| C11 | CLI: ~~`tar.gz` archives built on Windows may not carry the executable bit~~ (**fixed in Stage 7**: `scripts/lib/TarGz.ps1` stores 0755); no `--quiet`/`--json` mode; no folder or multi-file support | CLI polish |
| C12 | Original findings that stay as documented limits: no secure delete (SSDs cannot guarantee it); AES-CBC+HMAC format v1 only | See `docs/SUGGESTIONS.md` |
| C14 | **DONE (Stage 9.0):** the same-file check now follows every link in the input path and the output's folders and ignores case and Unicode normalisation (`FileIdentity.AreSameFile`), so a folder link or case alias of the input is refused before any work | Security review R2. Hard links need no check (the rename replaces only that name); bind mounts are not detected. Tests in `FileIdentityTests` run on the Ubuntu and macOS CI |
| C15 | **DONE (Stage 9.0):** the retry loop takes its delete and pause as parameters, so `TryDeleteFile_FailsTwiceThenSucceeds_...`, `..._AlwaysFails_...` and `..._FirstTrySucceeds_...` count attempts and pauses exactly; the same-file branch has Core tests (`EncryptAsync_OutputIsTheInputWithDifferentCase_...`, `FileIdentityTests`) | Security review R4. `TryEmpty` failing on a healthy file stays untestable (Stryker comment kept) |
| C16 | **DONE (Stage 9.0):** WPF manifest states `asInvoker` (Stage 6); a decrypted temp file on Windows is now created with an owner-only ACL that inherits nothing, and the rename keeps it for the result (`AtomicFileWriter.CreateOwnerOnlyWindowsFile`) | Security review R5, row 20 |
| C17 | **DONE (Stage 9.0):** the CLI reads `--password-stdin` as UTF-8 on every system (Stage 7), and `docs/CLI_README.md` now warns that Windows PowerShell 5.1 may pipe non-ASCII as `?` and recommends `pwsh` or `$OutputEncoding = [Text.UTF8Encoding]::new()` | Security review R6. The program cannot detect the `?` itself: it is a valid character |
| C18 | **Code part DONE (Stage 9.0):** `MainViewModel` takes an optional `TimeProvider`; tests check the 99/100 ms boundary, a second operation and a late report exactly (`Progress_At99And100Milliseconds_...`, `Progress_SecondOperation_...`, `Progress_LateReport...`). **DONE (Stage 9.1):** Stryker on Presentation 83.06 % → 100 % (QUALITY_REPORT §9.1) | Second review R4 |
| C13 | Encrypt/decrypt do not overlap CPU work with the final disk flush: 100 MB takes about CPU time + disk time (1.4 s) instead of the larger of the two (about 0.9 s on the HDD) | Measured in Step 5.1; fix means a write-behind or periodic flush in the crash-safe path, so it needs its own design and tests |
| C19 | **Half done (Stage 7 review):** a Save dialog that does not block the window (Linux portal) could let the user change the checked password or start a second operation. Fixed: inputs and actions are locked while the dialog is open (`IsChoosingOutput`) and the operation uses the password checked before it. Open: Avalonia's `ShowOverwritePrompt` may not be honoured by every Linux portal backend, so an existing file could be replaced without asking | Check on a real Linux desktop (checklist); if no prompt appears, ask in `AvaloniaFileDialogService` when the file exists |
| C20 | Avalonia window gaps versus WPF: no Caps Lock warning (Avalonia has no API to read the Caps Lock state); Open folder opens the folder but cannot select the file (no `/select` equivalent in the launcher); the macOS app bundle has no icon (`.icns` not made) | Stage 7; documented in the window's code |
| C21 | Avalonia window has no automated UI test on a real (non-headless) desktop and no screen-reader check; the headless test covers bindings, clipboard guard and one encrypt/decrypt round trip | Stage 7; manual checklist in `docs/NEXT_STEP_PROMPT.md` |
| C22 | **DONE (Stage 9.1):** Stryker on the CLI's pure logic (argument parser, password and path resolvers): 82.86 % → 100 % (QUALITY_REPORT §9.1) | Recorded in Stage 8; Core has 100 %, Presentation is C18 |
| C23 | Stage 9.0 review, low: `FileIdentity` collapses `..` inside a link target as text (a target like `sub/../x` where `sub` is a link can be missed); WPF drop highlight may flicker when the pointer crosses a child of the drop zone; no headless test of Enter-to-Confirm in Avalonia | Contrived or cosmetic; add the Avalonia key test in 9.1 |
| C24 | A password on the common-password list (such as `Password1234`) is only rated Weak and can still be used; advice alone does not stop it. Decided 2026-11-25: no "Encrypt anyway?" dialog (clicked through by habit); instead refuse listed passwords like Too short, and grow the list (Arabic too, `docs/SUGGESTIONS.md`) | Small Core + ViewModel change with tests; Stage 9.x or a later release, not a merge blocker |

## D. How to burn this down

1. B1 and B5 together (a fix and its test), one commit per item, run `scripts/verify.ps1` once at the end.
2. B2 and B6, then C1 (measure compression first) and C3.
3. B3 with a person and a screen reader; C2, C6 and C8 need other people or other machines.
4. B4 and C5, C7, C9 are decisions: write each into `docs/SUGGESTIONS.md` or an ADR before building.
5. Finish by re-running an independent review (same brief as the first) and update the report with the new findings.

## E. Second independent review (Step 5.6, product owner + tester, read-only, changed areas only)

No High findings. Fixed straight away: **R1** (Medium: a failed Browse or drop kept the old file beside an error that did not
name the new one; the message now reads `Couldn't open "x". ...`, test `OpenFile_BadDropAfterAGoodFile_KeepsThePreviousSelection`),
**R3** (a trailing separator in `--output` is refused, test extended), **R6** (the 100 % mutation score now says how many
mutants are disabled). Answered or recorded:

| # | Sev | Finding | Decision |
|---|---|---|---|
| R2 | Low | Cancelling Save reset the state even after a success | Fixed: only a `Failed` state is reset (after a success the file is cleared, so the case cannot be reached from the screen) |
| R4 | Low | The throttle test covers the first report, skipped reports and the 100 % bypass, not the 100 ms boundary, a second operation or a late report; `Stopwatch` is not injectable and Stryker runs only on Core | **Fixed (Stage 9.0, C18):** `TimeProvider` injected, the three tests added. Stryker on Presentation done in Stage 9.1: 100 % |
| R5 | Info | The bar can lag a few percent during a long final flush | Accepted (cosmetic; 100 % is always shown) |

## F. Final review (Stage 9.1, six read-only reviewers, one per area, every finding checked against the code)

Areas: Core crypto and files, Presentation ViewModel, WPF + Avalonia windows, CLI, tests and CI/scripts, documents.
No High findings; the crypto design (tag over header and ciphertext, constant-time compare, verify before the padding is
touched, HKDF key split, bounded iteration count, wiped key buffers) was confirmed sound. Each fix below is one commit.

| # | Sev | Finding | Decision |
|---|---|---|---|
| CORE-1 | Medium | `/dev/zero` (Linux/macOS) reports length 0 and never ends: encryption ran until the disk was full | **Fixed:** reading more bytes than the length at the start throws `IOException`; tests with a device-like stream and with `/dev/zero` (Unix only). **Open:** opening a FIFO blocks in `open()` (also in `FileDetailsReader`); rare, needs a file-type probe |
| CORE-2 | Low | `P@ssw0rd2024`, `W3lc0me2024!` rated Strong: the look-alike reading also turned the suffix into letters | **Fixed:** a third reading drops trailing digits and symbols first; tests |
| CORE-3 | Nit | `Thread.Sleep` in the delete retry can block the caller for ~0.4 s when an already-cancelled token meets a locked temp file | Accepted (rare combination; documented here) |
| VM-1 | Medium | Browse did not lock the window while the Open dialog was open (a non-blocking Linux portal let a file be swapped mid-operation) | **Fixed:** `IsChoosingOutput` became `IsFileDialogOpen` and covers both dialogs; test |
| VM-2 | Low/Med | Same-file check by text only: a folder link or Unicode alias reached the safety net as "unexpected" | **Fixed** with CLI-1: `FileIdentity` is public and both front ends call it; tests |
| VM-3 | Nit | `OpenFilesCommand` missing from the change-notification lists | **Fixed** |
| VM-4 | Nit | Disk-full HResult comment named the wrong constant | **Fixed** |
| UI-1 | Medium | WPF: if the operation ended while the "close?" question was open, Yes left the window open and it closed later by itself | **Fixed:** checks again after the answer, like Avalonia |
| UI-2 | Medium | WPF status changes were not announced (LiveSetting without `LiveRegionChanged`) | **Fixed:** the window raises the event. **Open:** check with Narrator/NVDA (B3) and the same check for Avalonia |
| UI-3 | Low | WPF: the collapsed plain-text box holds the password even while "Show password" is off | **Fixed (2026-12-19):** the visible boxes are written only while shown and emptied when hidden; FlaUI test `ShowPassword_TickedUntickedAndTickedAgain_KeepsTheTextTypedWhileHidden`; TESTPLAN A17-A18 run on the real app (A17 found USR-2, below) |
| UI-4 | Nit | WPF `MaxHeight` taken from the primary screen only | Accepted (documented; a second, shorter monitor can still clip) |
| UI-5 | Nit | Avalonia test name said "Weak" for a Too short password | **Fixed** (renamed) |
| CLI-1 | Med/High | Output = input through a link: Core's `ArgumentException` crashed the CLI with a stack trace | **Fixed** (see VM-2); a link loop is refused with the same message |
| CLI-2 | Medium | Every Ctrl+C was swallowed, so a wait on a silent pipe could not be stopped | **Fixed:** the second Ctrl+C ends the process |
| CLI-3 | Medium | `--password-stdin` at a terminal echoed the password | **Fixed:** refused with a plain message; test |
| CLI-4 | Low | The error was glued to the progress line ("… 100 %Error: …") | **Fixed:** the line ends first; test |
| CLI-5..7 | Low/Nit | `-o --force` wrote a file named `--force`; a second `-o` won silently; no `--`; `encrypt --help` was an error | **Fixed**; tests |
| CI-1 | Medium | The WPF FlaUI tests were skipped in every gate (env var never set) | **Fixed:** a CI step runs them with `SECUREFILE_UI_TESTS=1` (4/4 pass locally). The local pre-push gate still skips them (needs a free desktop) |
| CI-2 | Low/Med | gitleaks comment claimed a full-history scan on every run | **Fixed** (wording). Open idea: a weekly scheduled full scan |
| CI-3 | Low | A delete-retry test raced a timer against the retry budget (a likely source of the rare unexplained failure) | **Fixed:** the lock is released inside the injected pause |
| CI-4 | Low | The Core coverage gate merged every test project's coverage | **Fixed:** measured with Core.Tests alone (97.9 % / 95.8 %) |
| CI-5 | Low | The pre-push gate checked the working tree, not the pushed commit | **Fixed:** a dirty tree refuses the push |
| CI-6 | Low | No job timeouts (6 h default) | **Fixed:** 30 minutes per job |
| CI-7 | Nit | A failed format check did not say which file | **Fixed** |
| DOC-1..7 | Med/Low | TESTPLAN A15 said red for Weak; A19-A22 on one line; ADR-06 named CryptoStream; ADR files promise; beta2 ARM zip; Enter key; README "every change" | **Fixed**, one commit per document |

### F2. Found after the final review (user report, 2026-11-25)

| Id | Severity | Finding | Decision |
|---|---|---|---|
| USR-1 | High | WPF: every keystroke rewrote all four password boxes, including the `PasswordBox` being typed in, which moves its caret to the start; after leaving the box and clicking back, new characters went in front, hidden behind the dots. Present since `v0.1.0-beta1`; Avalonia and the CLI were not affected. | **Fixed** before `v0.1.0-beta3`: only a box whose text differs is written. FlaUI regression test `HiddenPassword_TypingAfterLeavingAndClickingBackAtTheEnd_AddsToTheEnd` failed before the fix. Lesson: the WPF unit-test gap (no unit tests by design) let it through; the UI suite now covers typing, not only `SetValue`. |
| USR-2 | Medium | WPF: after typing with "Show password" ticked and unticking it, the caret of the hidden box was at the start, so the next characters went in front, unseen behind the dots (found running TESTPLAN A17, 2026-12-19; also in `v0.1.0-beta3`). When encrypting, the confirmation box usually catches it. | **Fixed:** `SetHiddenBox` moves the caret to the end after writing the box. The UI test pressed End first, which hid the bug; without that key it failed before the fix (`xhello`) and passes after it. |
