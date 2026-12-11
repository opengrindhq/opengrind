# Releasing

How a maintainer ships the apps, publishes the catalog and deploys the API. Every step runs from `jobs/local/local.sh`; the script each one calls says the details in its header. Nothing here runs by itself, except raising an app's `latest` once it can be installed, which the maintainers' hourly Publisher does.

The keys these steps need come from the maintainers' key kit. Never commit them, and never paste them into a chat or an issue.

## The Mac app

1. Merge what goes in to `main`. Run `jobs/local/local.sh check` and `jobs/local/local.sh tests` on it. CI (`.github/workflows/ci.yml`) runs the Swift suite on a GitHub Mac and `dotnet test` on a GitHub Windows machine when app code changes, and both weekly; for a release, start a run by hand (Run workflow) on the commit you'll tag.
2. Try it without keys: `jobs/local/local.sh release --dry-run`. It builds an ad-hoc signed app and DMG in `mac/build/release-dry-run/`.
   The DMG needs Python 3.11 or later: `mac/scripts/make-dmg.sh` installs dmgbuild into `mac/build/dmgbuild/` on first use. Its window picture and disk icon are drawn in `mac/scripts/app/dmg/`; after changing a drawing there, run `mac/scripts/make-dmg-art.sh` and commit what it renders.
3. Tag the commit `v<X.Y.Z>`: the tag is the version. Check out the tag in a clean checkout.
4. Run `jobs/local/local.sh release`.

The real release needs three things in your login Keychain, all from the key kit:

- the Developer ID Application identity (its certificate and private key),
- a notarytool profile, saved with `xcrun notarytool store-credentials` from the App Store Connect key,
- Sparkle's update key (`generate_keys -f` imports it).

And these in the environment: `OPENGRIND_SIGN_IDENTITY`, `OPENGRIND_NOTARY_PROFILE` and `OPENGRIND_RELEASE_URL`. `mac/scripts/release.sh` says what each one holds, and the optional ones.

It checks every key before the long build, so a missing one fails in seconds. When it's done, it prints the `gh release create` line. That line uploads the appcast and every file the appcast names: the new DMG, the delta update from each version still listed, and any older DMG kept in `mac/build/release/`, whose link the appcast now points at this release. Once the release is published, the maintainers run the Publisher straight away. It sets `mac.latest` in `jobs/publish/apps.json` and publishes, so open apps learn about the new version in minutes. Otherwise the hourly Publisher does it within the hour. Every Mac is offered the update at once. To spread a risky release over a week instead, set `OPENGRIND_ROLLOUT_SECONDS=86400`, which offers it to a seventh of the Macs a day. `mac.min` stays a hand change.

Keep `mac/build/release/` between releases: the appcast there keeps the last few versions.

What 1.0.0 showed, on an Apple silicon maintainer's Mac:

- The whole `release` run took about 6 minutes: the release build, signing, then two notarizations (the app as a zip, then the DMG), each accepted by Apple in about 2 minutes. On a GitHub Mac the same run took over an hour, the Swift suite alone more than an hour, so releases are made on a maintainer's Mac and the workflow below is the fallback.
- A run can fail at signing with "The timestamp service is not available": Apple's timestamp server, not us. Run it again.
- `OPENGRIND_RELEASE_URL` is `https://github.com/<owner>/<repo>/releases/download/v<X.Y.Z>`, and the DMG's name stays `OpenGrind-<X.Y.Z>.dmg`, so the appcast's link and the site's download link line up.
- After `gh release create`, download the DMG from the release's URL and check it the way a stranger's Mac will: `spctl -a -t open --context context:primary-signature -v OpenGrind-<X.Y.Z>.dmg` must say `Notarized Developer ID`, and so must `spctl -a -t exec -v` on the app inside it.
- A DMG rebuilt after publishing gets a new update signature, so its appcast must be made again with it (rerun `release`) and both uploaded together (`gh release upload v<X.Y.Z> <dmg> <appcast> --clobber`).

### From GitHub, once Actions is on

The Release workflow (`.github/workflows/release.yml`) does the same on a GitHub Mac, with no keys on anyone's computer. Push the tag, then in the Actions tab open Release, choose Run workflow and give the tag. It waits for CI on the tagged commit and stops unless that run passed, then runs the quick checks. In CI, Sparkle's tools get the update key on stdin (`OPENGRIND_SPARKLE_KEY_B64`): read from a runner's Keychain, the key waits on an access prompt nobody can click, and the job hangs. GitHub's Mac runs the Swift suite several times slower than a maintainer's Mac, and its time limits fail there: when only CI's Mac job failed, run `jobs/local/local.sh tests` at the tag and tick mac_suite_ran_locally. The keys are secrets of the repo's `release` environment; the workflow names the ones it reads. The signing identity's name is that environment's variable `OPENGRIND_SIGN_IDENTITY`.

Tick `dry_run` to do everything, signing and notarizing included, but upload nothing: the DMG and the appcast are kept as the run's artifact for a week. The tag must still exist. Do this before the first real release from a new repo or a new runner.

## The Windows app

1. Build the packages with `jobs/local/local.sh windows-release`, which runs `windows/tools/package.sh` on the Windows build VM. Pass the Store's identity for the reserved name (`-IdentityName`, `-Publisher`, `-PublisherDisplayName`). `docs/two-apps.md` ("Build a Windows release") has the steps and the options.
2. Try the package with `--test` or `--tour` before you upload it.
3. Upload the `.msixupload` file in Partner Center, and submit it. Each new submission asks again why the package declares `runFullTrust` (Submission options): a WinUI desktop app runs as a full-trust process, and it runs the person's code with the language runtimes it downloads into its own data folder. For 1.0.0, certification and publishing took about 35 minutes. The Store signs it, so it needs no certificate of ours.
4. Nothing more for the banner. Right after submitting, the maintainers start a watch that checks the Store every 5 minutes. When the Store serves the new version, the watch runs the Publisher, which sets `windows.latest` in `jobs/publish/apps.json`, pushes that to `main` and publishes. The hourly Publisher does the same within the hour if no watch is running. That's what puts the "OpenGrind x.y.z is out" banner in apps that are already open; its Update opens the Store. An open app sees it at its next check: at launch, when its window comes back after an hour, or Settings → Account & data → Check now. Raise `windows.min` by hand, and only when older versions can no longer read the data: it gives them the Update required screen.

Until the Release workflow builds Windows too, this is done by hand.

## The Linux app

The Linux release ships self-contained ReadyToRun `AppImage`, `.deb`, and `.tar.gz` packages for `x64` and `arm64`, the `install.sh` user-space installer, and an Ed25519-signed `linux-update.json` manifest (`formats/linux-update.schema.json`), built on `ubuntu:22.04` for a glibc 2.35 baseline.

1. Run `jobs/local/local.sh linux` to verify the Linux test suite and headless tours.
2. Build locally with `jobs/local/local.sh linux-release` (pass `--docker` to build in the pinned `ubuntu:22.04` container, `--arch x64` or `--arch arm64`, and `--base-url` + `OPENGRIND_LINUX_UPDATE_KEY_B64` / `OPENGRIND_LINUX_UPDATE_KEY_ID` to sign `linux-update.json`). `OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET` is injected only during publish and restored on exit.
3. The Release workflow (`.github/workflows/release.yml`) builds `linux-x64` (`ubuntu-22.04`) and `linux-arm64` (`ubuntu-22.04-arm`), signs `linux-update.json` with `OPENGRIND_LINUX_UPDATE_KEY_B64` / `OPENGRIND_LINUX_UPDATE_KEY_ID` from the `release` environment, and attaches all packages, `install.sh`, and `linux-update.json` to the tag's GitHub release (or keeps them as a run artifact on `dry_run`).
4. Set `apps.linux.latest` (and `apps.linux.update`, pointing at `https://github.com/opengrindhq/opengrind/releases/latest/download/linux-update.json`) in `jobs/publish/apps.json` and publish. Writable AppImages (including `install.sh` installs) self-update in place after verifying the Ed25519 signature, byte size and SHA-256; `.deb` installs open the new `.deb` download link, and read-only or `.tar.gz` installs open their download link.

## Publishing the catalog

`jobs/local/local.sh publish` builds the shards and the signed pointer, passes the gates and uploads them. It needs the pointer's signing key and the Cloudflare account and token; `jobs/publish/publish.py` lists the variables.

1. Run `jobs/local/local.sh publish --dry-run` first. It needs no keys and uploads nothing.
2. Run `jobs/local/local.sh publish`.
3. Run `jobs/local/local.sh smoke`. It reads what is live as a fresh app would. With `--rollback`, it puts the earlier version back if the new one is broken. Its exit codes are in `jobs/publish/smoke.py`.

The catalog build uses every core. Set `OPENGRIND_BUILD_JOBS` to use fewer; the files come out the same. A scheduled `--kind hourly` run stops in seconds, and says so, when nothing it builds from has changed since the live version: the commit, the evidence file, the community's rows, the day. It needs a clean checkout to tell. Daily and weekly runs always build. The same commands run on Linux; the Apps checks there need `bwrap`.

## Deploying the API

`jobs/local/local.sh deploy-server` applies the database migrations, deploys the Worker in `server/`, and sets its secrets if they aren't set yet. It needs the Cloudflare token and the two secret values, from the environment or the file `OPENGRIND_ENV_FILE` names. A third, `OPENGRIND_API_ANTHROPIC_KEY`, is optional: without it the API's question matching answers 503 and the app falls back to its own search. It prints none of them.

Publishing never deploys the API, and deploying never publishes. Do each one only when its part changed.
