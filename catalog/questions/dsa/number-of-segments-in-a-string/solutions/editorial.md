## Split on spaces and keep the non-empty parts

Cut the string at every space. Each piece between two spaces is either a segment or empty. Repeated spaces and spaces at either end leave empty pieces, so count only the pieces that hold a character. Time O(n), space O(n) for the pieces.

## Count where segments begin

Every segment has one first character, and a character starts a segment when it is not a space and the character before it is a space (or there is no character before it). So walk the string once and count those starts.

Keep one flag: whether the last character was a space. It starts as true, so the first character of the string counts when it is not a space. Time O(n), space O(1).

Walkthrough on `a1-b2 c3!`:

- `a`: not a space, and the flag is true. Count 1. The flag becomes false.
- `1`, `-`, `b`, `2`: not spaces, and the flag is false. Nothing counts.
- Space: the flag becomes true.
- `c`: not a space, and the flag is true. Count 2. The flag becomes false.
- `3`, `!`: nothing counts.

The total is 2, which matches the two segments `a1-b2` and `c3!`.
