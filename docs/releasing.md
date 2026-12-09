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

It checks every key before the long build, so a missing one fails in seconds. When it's done, it prints the `gh release create` line to upload the DMG and the appcast. Once that release is published with both files, the hourly Publisher sets `mac.latest` in `jobs/publish/apps.json` and publishes within the hour, so the apps learn about the new version. `mac.min` stays a hand change.

Keep `mac/build/release/` between releases: the appcast there keeps the last few versions.

### From GitHub, once Actions is on

The Release workflow (`.github/workflows/release.yml`) does the same on a GitHub Mac, with no keys on anyone's computer. Push the tag, then in the Actions tab open Release, choose Run workflow and give the tag. It waits for CI on the tagged commit and stops unless that run passed, then runs the quick checks. GitHub's Mac runs the Swift suite several times slower than a maintainer's Mac, and its time limits fail there: when only CI's Mac job failed, run `jobs/local/local.sh tests` at the tag and tick mac_suite_ran_locally. The keys are secrets of the repo's `release` environment; the workflow names the ones it reads. The signing identity's name is that environment's variable `OPENGRIND_SIGN_IDENTITY`.

Tick `dry_run` to do everything, signing and notarizing included, but upload nothing: the DMG and the appcast are kept as the run's artifact for a week. The tag must still exist. Do this before the first real release from a new repo or a new runner.

## The Windows app

1. Build the packages with `jobs/local/local.sh windows-release`, which runs `windows/tools/package.sh` on the Windows build VM. Pass the Store's identity for the reserved name (`-IdentityName`, `-Publisher`, `-PublisherDisplayName`). `docs/two-apps.md` ("Build a Windows release") has the steps and the options.
2. Try the package with `--test` or `--tour` before you upload it.
3. Upload the `.msixupload` file in Partner Center, and submit it. The Store signs it, so it needs no certificate of ours.
4. Nothing more for the banner. Once the Store serves the new version, the maintainers' hourly Publisher sets `windows.latest` in `jobs/publish/apps.json`, pushes that to `main` and publishes, all within the hour. That's what puts the "OpenGrind x.y.z is out" banner in apps that are already open; its Update opens the Store. An open app sees it at its next check: at launch, when its window comes back after an hour, or Settings → Account & data → Check now. Raise `windows.min` by hand, and only when older versions can no longer read the data: it gives them the Update required screen.

Until the Release workflow builds Windows too, this is done by hand.

## Publishing the catalog

`jobs/local/local.sh publish` builds the shards and the signed pointer, passes the gates and uploads them. It needs the pointer's signing key and the Cloudflare account and token; `jobs/publish/publish.py` lists the variables.

1. Run `jobs/local/local.sh publish --dry-run` first. It needs no keys and uploads nothing.
2. Run `jobs/local/local.sh publish`.
3. Run `jobs/local/local.sh smoke`. It reads what is live as a fresh app would. With `--rollback`, it puts the earlier version back if the new one is broken. Its exit codes are in `jobs/publish/smoke.py`.

The catalog build uses every core. Set `OPENGRIND_BUILD_JOBS` to use fewer; the files come out the same. A scheduled `--kind hourly` run stops in seconds, and says so, when nothing it builds from has changed since the live version: the commit, the evidence file, the community's rows, the day. It needs a clean checkout to tell. Daily and weekly runs always build. The same commands run on Linux; the Apps checks there need `bwrap`.

## Deploying the API

`jobs/local/local.sh deploy-server` applies the database migrations, deploys the Worker in `server/`, and sets its secrets if they aren't set yet. It needs the Cloudflare token and the two secret values, from the environment or the file `OPENGRIND_ENV_FILE` names. A third, `OPENGRIND_API_ANTHROPIC_KEY`, is optional: without it the API's question matching answers 503 and the app falls back to its own search. It prints none of them.

Publishing never deploys the API, and deploying never publishes. Do each one only when its part changed.
