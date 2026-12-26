## Pattern

Counting in blocks. When a list is in order and splits into equal blocks, one division says which block holds a position.

## Key insight

Strings that start with the same letters sit together. After the first letter, every place has exactly two allowed letters, so all blocks at a place are the same size, a power of two. Divide the number of strings to skip by that size. The quotient picks the letter, and the remainder is what is still to skip inside its block.

## Questions that lead there

1. Show `question`. What does position 4 hold, and how did you find it?
2. How would you make every valid string, with nothing missed? Which order would you try the letters in?
3. Show `every-string`, then step through it. Why does the list come out in order without being sorted?
4. In that tree, how many lines leave the first box? How many leave each box after it?
5. So how many valid strings are there of length 3? Of length 10?
6. How do you know, before building anything, that there is no string at position `k`?
7. How many strings come before string `k`?
8. Show `pass-blocks` at its start. We want string 7. How many rows can we pass whole?
9. Take the first step. What is left to skip, and which letters may come next?
10. How big is a block now? Step through the rest, saying the division before each step.
11. Why is nothing left to skip after the last letter?

## Traps

- **Throwing away the last string.** Ask: "There are six strings of length 2. Does position 6 exist?" Let them run `last-of-length-two`.
- **Dividing k instead of k - 1.** Ask how many strings come before the first one. Let them run `example-1`.
- **Three letters at each later place.** Ask how many letters can follow a given letter, and how many strings each one leads. Let them run `length-three-fourth`.
- **Not keeping the remainder.** Ask what is left to skip once a letter is chosen. Let them run `length-five-group`.
- **Indexing into all three letters.** The quotient counts only the allowed ones. Ask what index 1 means right after b. Let them run `example-2`.

## Prerequisites

- Recursion that adds one letter at a time.
- Division with a remainder.
- Powers of two, and why two choices at each place multiply.
