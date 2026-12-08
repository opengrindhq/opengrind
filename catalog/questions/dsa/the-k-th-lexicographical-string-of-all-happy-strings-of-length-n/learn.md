## Pattern

Build the answer one letter at a time, using counts to decide each letter instead of listing every string.

## Key insight

Once a first letter is fixed, the strings under it form a block of known size. After that, each position has exactly two allowed letters, so the size of each block halves as you go. Compare k with block sizes to pick each letter.

## Questions that lead there

1. How many valid strings are there in total for length 1? For length 2?
2. Once the first letter is fixed, how many valid strings of the full length share it?
3. After the first letter, how many letters can follow a given letter? Does that number change with position?
4. How do you know the total count is too small for k?
5. If k falls inside a block, what do you need to pass on to the next position?

## Traps

- **Off-by-one at the end.** Ask: "What is the last valid string when there are six of them?" Let them run `last-of-length-two`.
- **Wrong block size later.** Ask: "How many letters can follow a fixed letter, and how many strings sit under each?" Let them run `length-three-fourth`.
- **Forgetting the remainder.** Ask: "After you choose a letter, what is left of k?" Let them run `length-four-middle`.

## Prerequisites

- Counting with powers of two.
- Choosing letters by division and remainder.
