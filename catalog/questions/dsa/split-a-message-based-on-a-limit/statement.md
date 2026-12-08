You have a `message` and a positive whole number `limit`.

Cut `message` into `b` consecutive pieces, in order. Every piece must end with a tag `<a/b>`:

- `b` is the total number of pieces.
- `a` is the piece's own number, counting from 1 up to `b`.

Every piece except the last must be exactly `limit` characters long, tag included. The last piece may be shorter, but it must still fit within `limit` characters, tag included. Every piece must hold at least one character of `message` besides its tag.

If you remove the tags and join the pieces in order, you must get `message` back. Use as few pieces as you can.

Return the pieces as a list of strings. If `message` cannot be cut this way, return an empty list.

## Constraints

- `1 <= message.length <= 10^4`
- `message` contains only lowercase English letters and spaces
- `1 <= limit <= 10^4`
