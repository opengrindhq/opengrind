## Pattern

Read a text once and write a new string, where each character alone decides what is written for it.

## Key insight

A space becomes `@40`, and any other character stays the same. No other character matters, so reading the text once is enough and nothing already written has to move.

## Questions that lead there

1. Show `question`. What does the space become, and what does each letter become?
2. Is the new string as long as the text?
3. Suppose you put `@40` into the text itself. What happens to the characters after it?
4. To know what a character becomes, do you need to look at any other character?
5. So what could you write for each character, if you leave the text as it is? Show `one-pass`, then step through it.
6. Stop at the second space. Why does it get its own `@40`?
7. How do you know that no space is missed and none is merged?
8. What if you split the text into words and join them with `@40`? Show `split-loses-spaces`, then step through it. Where did the four spaces go?

## Traps

- **Replacing only the first space.** Ask: "What happens to the second space?" Let them run `three-words`.
- **Splitting into words.** Ask: "What should a space at the very start become?" Let them run `leading-spaces`.
- **Merging repeated spaces.** Ask: "How many pieces of `@40` do two spaces in a row give?" Let them run `double-space`.

## Prerequisites

- Reading a string one character at a time.
- Building a new string from pieces.
