## Pattern

Read a sequence once and remember one fact about what you have passed.

## Key insight

A block of ones can only start after a zero. So once a zero has been passed, any one that comes later means a new block has begun, and the answer is already known.

## Questions that lead there

1. Start with `1` and then a `0`. What does the next `1` mean?
2. What does a zero do to the block of ones you are in?
3. Does it matter how many zeros there are, or where they are?
4. What single fact about the past do you need to keep as you walk?
5. When can you stop early?

## Traps

- **Counting zeros.** Ask how many blocks of ones a string with one zero in the middle can make. Let them run `single-zero-split`.
- **Looking for two zeros in a row.** Ask what an alternating string looks like, and whether its zeros touch. Let them run `alternating-trap`.
- **Giving up at the first zero.** A zero at the end, or a run of zeros followed by nothing, does not split the ones. Ask what comes after it. Let them run `one-zero`.

## Prerequisites

- Looping over a string one character at a time.
- Boolean variables and early return.
