You get a string `s` of lowercase letters and a list of range shifts. Each shift is `[start, end, direction]`.

Apply the shifts one after another, in the order given. For a shift with direction `1`, move every letter from position `start` through position `end`, both included, one step forward in the alphabet. For direction `0`, move those letters one step back. The alphabet wraps around in both directions: after `z` comes `a`, and before `a` comes `z`. A letter that is not in the range stays as it is.

Return the string after every shift has been applied.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `1 <= shifts.length <= 5 * 10^4`
- `shifts[i].length == 3`
- `0 <= start <= end < s.length`
- `direction` is `0` or `1`
- `s` contains only lowercase English letters
