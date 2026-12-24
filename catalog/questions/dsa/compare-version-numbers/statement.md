A version string is a list of revisions joined by dots, such as `2.10.0`. Each revision is a whole number. Leading zeros do not change its value, so `01` and `1` are the same revision.

Compare two version strings, `version1` and `version2`, one revision at a time, from left to right. The first revision that differs decides which version is larger. If one version has fewer revisions, the missing ones count as zero.

The picture below shows the second example.

<figure data-figure="question"></figure>

Return:

- `-1` if `version1` is smaller than `version2`,
- `1` if `version1` is larger than `version2`,
- `0` if the two are equal.

## Constraints

- `1 <= version1.length, version2.length <= 500`
- `version1` and `version2` contain only digits and dots.
- Every version is valid: it has at least one revision, and no revision is empty.
- Every revision fits in a 32-bit signed integer.
