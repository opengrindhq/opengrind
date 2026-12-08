Take the given list of strings and join them into a ring, keeping their listed sequence.

Each piece may be flipped end for end or left as written, and you decide that separately for every piece.

Break the ring at any one spot to get a single line of text. You may read that line going around the ring, or read the ring the other way round after flipping the whole thing.

Return the greatest line you can produce this way, comparing letter by letter.

## Constraints

- `1 <= strings.length <= 50`
- `1 <= strings[i].length <= 50`
- Each string uses lowercase English letters only.
