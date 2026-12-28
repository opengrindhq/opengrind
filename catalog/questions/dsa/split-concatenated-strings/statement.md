You are given a list of strings, `strings`. Think of each string as a piece.

1. Flip any pieces you like. Flipping a piece reverses its letters. Decide for each piece on its own.
2. Join the pieces end to end, in the order listed, and join the last piece to the first. This makes a ring of letters.
3. Cut the ring at one place, inside a piece or between two pieces.
4. Start at the cut and read every letter once, going round the ring in either direction.

Return the lexicographically largest line you can read. That is the one that comes last in dictionary order: where two lines first differ, the one with the later letter in the alphabet is larger.

<figure data-figure="question"></figure>

## Constraints

- `1 <= strings.length <= 50`
- `1 <= strings[i].length <= 50`
- Each string uses lowercase English letters only. Strings may repeat.
