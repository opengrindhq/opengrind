You have a string `message` and a positive integer `limit`.

Cut `message` into `b` pieces, in order. Every piece ends with a tag `<a/b>`:

- `a` is the piece's own number, from 1 to `b`.
- `b` is the total number of pieces.

<figure data-figure="question"></figure>

Every piece except the last must be exactly `limit` characters long, tag included. The last piece may be shorter, but not longer. Every piece must hold at least one character of `message` besides its tag. A cut may fall anywhere, and spaces count as characters.

Removing the tags and joining the pieces must give back `message` exactly. Use as few pieces as you can.

Return the pieces as a list of strings. If `message` can't be cut this way, return an empty list.

## Constraints

- `1 <= message.length <= 10^4`
- `message` contains only lowercase English letters and spaces
- `1 <= limit <= 10^4`
