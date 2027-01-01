You get a string `s` made of lowercase letters, vertical bars `|` and asterisks `*`.

The bars pair up from left to right. The first and second bars form a pair, the third and fourth form the next pair, and so on. Every bar belongs to exactly one pair.

Return how many asterisks are outside every pair. An asterisk between the two bars of one pair is not counted. An asterisk between two different pairs is outside both, so it is counted.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 1000`
- `s` contains only lowercase letters, `|` and `*`.
- `s` contains an even number of `|`, which may be zero.
