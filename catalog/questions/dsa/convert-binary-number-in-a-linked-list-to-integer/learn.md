## Pattern

Build a number one bit at a time while reading a sequence once.

## Key insight

Each bit read later sits one place further left. Before adding it, everything built so far must move one place left. Doubling does that move.

## Questions that lead there

1. What is the value of the two bits 1 and 1, read in that order? What about 1 then 0?
2. When a new bit arrives, which part of the number already built changes, and by how much?
3. What arithmetic moves every digit of a number one place to the left?
4. Does the first bit you read need to know anything about the bits that follow it?
5. What should the number be before you read the first node?

## Traps

- **Starting at one.** Ask what the value is before any bit has been read. Let them run `only-zero`.
- **Reading from the wrong end.** Ask which bit should have the largest place value. Let them run `head-first-trap`.
- **Stopping early.** Ask what happens when a zero appears in the middle of the list. Let them run `zero-in-middle`.
- **Adding the bits.** Ask whether a one in the second place is worth the same as a one in the first. Let them run `all-ones`.

## Prerequisites

- Linked lists and a single pass over them.
- Place values in binary.
