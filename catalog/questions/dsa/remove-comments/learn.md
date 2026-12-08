## Pattern

Read the text once, character by character, and keep a small amount of state between the characters.

## Key insight

A block comment can hide line breaks. So the text being built has to survive from one source line to the next, and only a line that ends outside every block is finished.

## Questions that lead there

1. What does a double slash do to the rest of its line? What does a slash-star do to the characters after it?
2. Once you are inside a block comment, which characters can you ignore?
3. A block can start on one line and end on another. What do you need to remember at the end of the first line?
4. When is a line finished and ready for the answer? Is an empty line the same as a line of spaces?
5. Does a double slash inside a block comment mean anything? What about a slash-star inside a line comment?

## Traps

- **Clearing the line at every break.** Ask: "What happens to the text before a block that closes on the next line?" Let them run `blank-lines-in-block`.
- **Overlapping markers.** Ask: "Can the closing star-slash use the slash of the opening slash-star?" Let them run `slash-star-slash`.
- **Double slash inside a block.** Ask: "Is a line comment still active inside a block comment?" Let them run `slashes-in-block`.
- **Lines of spaces.** Ask: "Is a line that holds only spaces empty?" Let them run `spaces-kept`.

## Prerequisites

- Indexing into strings and reading two characters at a time.
- A loop with a variable step size.
