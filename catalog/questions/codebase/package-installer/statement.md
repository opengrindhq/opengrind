You've just joined the team that owns a small package installer. Teams publish releases of their packages to a registry, each saying which other packages it requires, and the installer works out what to install and in what order.

Users have reported wrong installs. Product also wants a way to remove packages, and the registry has grown far past what the installer was ever tried on.

The tests call the `Installer` class in `{{path:installer}}`:

- `Installer()` starts with an empty registry and nothing installed.
- `{{sig:publish}}` adds a release, such as `{{sig:publish}}`. Requirements are separated by commas; each is a package name, then a space and a range, or just the name for any version. Publishing a version that is already there replaces what it requires. Publishing never changes what is installed: an installed release keeps the requirements it was installed with.
- `{{sig:install}}` installs a release of the package and everything it requires that isn't installed yet. It returns the releases it installed as `name@version`, joined by spaces, each after everything it requires, such as `"log@1.4.2 json@2.0.0 app@1.0.0"`, or `""` when nothing new was needed. An empty range means any version.
- `{{sig:installed}}` returns every installed release in the same form, in order of package name.

**Versions** have up to three whole numbers, such as 1.4.2. Missing numbers count as 0, so 2.1 is 2.1.0, and a version is always shown with three numbers. Versions compare number by number, the first number first.

**Ranges** are one or more conditions separated by spaces, and a version must meet all of them:

- `*`, or no range: any version. `1.2.0` or `=1.2.0`: exactly that version.
- `>=1.2.0`, `>1.2.0`, `<=1.2.0`, `<2.0.0`: compared with that version.
- `^1.2.0`: 1.2.0 or higher, with the same first number. When the first number is 0, with the same first two numbers: `^0.4.1` accepts 0.4.1 and the higher 0.4 versions.
- `~1.2.0`: 1.2.0 or higher, with the same first two numbers.

**How an install chooses.** For the package named, the installer picks the highest published version the range accepts. Then it does the same for each requirement of that release, in the order listed, finishing each requirement and everything under it before starting the next. Each package is installed in one version only: once a package is installed, or picked earlier in the same install, any later requirement of it must accept that version.

**When an install can't go ahead,** nothing is installed and `install` returns why:

- `cycle: b > c > b`: a package requires itself, directly or through others. The loop is listed from the package that was reached again.
- `conflict: log >=2.0.0 for app@1.0.0, have log@1.4.0`: the version of log that is installed, or was picked earlier, doesn't meet the range app requires.
- `missing: log ^3.0.0 for app@1.0.0`: no published version of log meets the range.

A requirement is checked in that order. For the package named in the install itself the message has no `for` part, as in `missing: log ^3.0.0`, and an install or requirement with no range shows `*`. Ranges are shown as written. Inputs are always well formed.

Run the tests to see where things stand.
