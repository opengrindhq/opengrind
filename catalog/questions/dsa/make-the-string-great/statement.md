A pair of neighbouring letters is bad when they are the same letter in different cases, such as `aA` or `Zz`. Removing a bad pair can bring two new letters together, and those can form another bad pair. Keep removing bad pairs until none are left.

Return the string that is left. The answer is the same no matter which bad pair you remove first. The answer may be empty.

## Constraints

- `1 <= s.length <= 100`
- `s` contains only lowercase and uppercase English letters.
