## Build the answer as you scan

Walk the string once from left to right. Each character decides one piece of the answer. A space becomes the three characters `@40`, and any other character is copied as it is. Put the pieces together at the end.

No character depends on another one, so no character has to be looked at twice. Because each space grows into three characters, the answer can be longer than the input, so the output needs room for every piece.

Walkthrough on `hello world`:

- `h`, `e`, `l`, `l`, `o` are copied: `hello`.
- The space becomes `@40`: `hello@40`.
- `w`, `o`, `r`, `l`, `d` are copied: `hello@40world`.

Complexity: O(n) time, where n is the length of the text, because each character is handled a fixed number of times. O(n) space for the answer.

A library replace call does the same work in one line. Knowing what the one-pass version does is what matters in an interview, because it shows why every space is handled, not just the first one.
