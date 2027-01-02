You are given a string `text` of lowercase English letters. Cut it into one or more non-empty pieces, in order, using every letter. The list of pieces must read the same from both ends: the first piece equals the last, the second equals the second to last, and so on.

If the number of pieces is odd, the middle piece has no partner and can be anything. Leaving `text` whole is allowed and counts as one piece.

Return the largest number of pieces you can make.

The picture shows one way to cut the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= text.length <= 1000`
- `text` has only lowercase English letters
