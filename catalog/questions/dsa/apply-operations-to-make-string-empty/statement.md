You are given a string `s`. Run rounds on it until nothing is left.

In each round, go through the letters from `a` to `z`. For each letter, delete its earliest copy that is still in the string. A letter with no copies left is skipped. Once a round is done, the next round starts from what remains.

Return the string as it stands just before the round that empties it.

## Constraints

- `1 <= s.length <= 5 * 10^5`
- `s` contains only lowercase English letters
