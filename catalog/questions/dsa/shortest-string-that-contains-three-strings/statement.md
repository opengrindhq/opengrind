You are given three strings `a`, `b` and `c`. Find the shortest string that contains all three of them as substrings. A substring is a run of letters that sit next to each other inside a string.

If several strings have that shortest length, return the lexicographically smallest one. At the first position where two strings differ, the smaller one has the letter that comes earlier in the alphabet.

The three strings may be equal, and one may sit inside another.

The picture shows the second example. Each string stands above its own letters in the answer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a.length, b.length, c.length <= 100`
- `a`, `b` and `c` use only lowercase English letters.
