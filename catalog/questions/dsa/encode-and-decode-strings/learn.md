## Pattern

Pack many pieces into one string by writing each piece's size before it, so the reader never has to search for where a piece ends.

## Key insight

Any separator can also appear inside a string. If the decoder knows how many characters the next string has, it can take them whole and never look inside them.

## Questions that lead there

1. Show `question`. The two machines share only the one string. What must decode be able to find in it?
2. What is the simplest way to join the strings so they can be split again? Show `split-trap`, then step through it.
3. Why did three strings come back as four? Would a different separator character fix it?
4. Suppose decode knew how long the next string is before reading it. Would it need a separator at all?
5. Where can that number go so decode reads it first? How does decode tell where the number's own digits stop?
6. Show `round-trip`, then step through it. While it packs, what goes in front of each string?
7. While it unpacks, where does each step look for a colon, and which characters does it never look at?
8. These strings hold colons and digits. Why can none of them confuse decode?
9. What does an empty string become, and does it come back?

## Traps

- **A separator inside a string.** Ask what happens when a string holds the separator. Let them run `edge-separator-chars`.
- **Empty strings vanish.** A decoder that drops empty pieces loses real strings. Let them run `edge-all-empty`.
- **A one-digit length.** Ask what a string of eleven characters writes in front of it. Let them run `edge-two-digit-lengths`.
- **Searching from the start.** Looking for the colon from the start of the text, not from the current position, finds the first header's colon every time. Let them run `edge-digits-and-colons`.

## Prerequisites

- Reading and slicing a string by position.
- Turning digits into a number and back.
- Walking a string left to right with a current position.
