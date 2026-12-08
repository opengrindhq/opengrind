Each attempt is a list of knock times in milliseconds, sorted from earliest to latest. A stored pattern is a list of gaps in milliseconds. The first gap is the time from the first knock to the second, the second gap is the time from the second knock to the third, and so on.

An attempt matches the pattern when it has exactly one more knock than the pattern has gaps, and every knock gap is within `tolerance` milliseconds of the stored gap at the same position, whether it runs too long or too short. A difference of exactly `tolerance` still counts as within.

Return `unlock` when the attempt matches and `deny` when it does not.

## Constraints

- `1 <= len(pattern) <= 10^5`
- `1 <= len(knocks) <= 10^5 + 1`
- `0 <= pattern[i] <= 10^9`
- `0 <= knocks[i] <= 10^9`, and `knocks` is in nondecreasing order
- `0 <= tolerance <= 10^9`
