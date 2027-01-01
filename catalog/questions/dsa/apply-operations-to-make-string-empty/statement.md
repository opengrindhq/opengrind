You are given a string `s`. Delete its letters in rounds until nothing is left.

In one round, go through the letters from `a` to `z`. For each letter, delete its earliest copy still in the string. Skip a letter that has no copies left. The next round starts from what remains.

Return the string as it stands just before the round that empties it. Its letters stay in the order they have in `s`. If the first round empties the string, return `s` itself.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 5 * 10^5`
- `s` contains only lowercase English letters
