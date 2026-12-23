A product has `n` versions, numbered from 1 to `n`. From some version on, they are all bad: once a version is bad, every later version is bad too.

You are given `n` and a check, `is_bad_version(version)`, which says whether one version is bad. Return the number of the first bad version, using as few checks as you can.

At least one version is bad, so there is always an answer. The first bad version may be version 1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 2^31 - 1`
- At least one version is bad.
