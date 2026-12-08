## Pattern

A stream of words wrapped onto lines, where the line you are on decides what the next line looks like.

## Key insight

A line's outcome depends only on the word it starts with. Work that out once per possible starting word, and the screen becomes a short walk through lookups instead of a word-by-word replay.

## Questions that lead there

1. Typing word by word is correct. How many placements can a big screen need?
2. Once a line starts with a given word, does anything before it still matter?
3. How many different starting words can a line have?
4. For each starting word, what do you need to know about the line: where the next one starts, and what finishes on it?
5. With those answers in a table, how many steps does it take to walk all the rows?

## Traps

- **Forgetting the space.** Ask whether two words side by side need room for the space between them. Let them run `no-space-room`.
- **Starting a new line after a copy ends.** Ask whether the next word has to wait. Let them run `copy-breaks-line`.
- **Counting a copy too early.** A copy is finished on its last word, not its first. Let them run `exact-fill`.

## Prerequisites

- Simulating a process step by step.
- Arrays, and indexing with a modulus so the sequence can wrap around.
