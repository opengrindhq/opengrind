A license key is a string `s` made of letters, digits and dashes. The dashes only separate the key into pieces, so they carry no meaning of their own. You are also given a whole number `k`.

Reformat the key so that:

- every block after the first has exactly `k` characters,
- the first block has at least one character and at most `k` characters,
- blocks are joined by a single dash,
- every letter is uppercase.

Return the reformatted key. If the key has no letters or digits, return an empty string.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only English letters, digits and dashes `-`
- `1 <= k <= 10^4`
