You are given a string `s` made only of `0` and `1` characters, and an integer `frame`.

Cut `s` into consecutive pieces, so every character is in exactly one piece. Each piece must follow two rules:

- It is at most `frame` characters long.
- It holds at least one pair of equal neighbours, `00` or `11`.

So `110` holds an equal pair, and you may use it if it fits in `frame`. You may never use `0101`, because its characters alternate. Nor a single character, because it has no neighbour in the piece.

<figure data-figure="question"></figure>

Return the fewest pieces `s` can be cut into. If no cut follows the rules, return `-1`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the characters `0` and `1`
- `1 <= frame <= 10^5`
