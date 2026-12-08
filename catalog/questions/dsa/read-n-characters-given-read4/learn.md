## Pattern

A helper that hands out a few items at a time. Ask it for more until you have enough, and copy only what it says it gave you.

## Key insight

The count from the helper is the only part of its answer you can trust. The slots past that count are not yours to copy, and a short answer is not the end of the story: it may be the last piece you need.

## Questions that lead there

1. One call gives at most four characters. What do you do when `n` is bigger than that?
2. What does the helper tell you about the buffer it filled, apart from the characters themselves?
3. The last call returned fewer than four. Is the file finished, and do you still need those characters?
4. How do you stop when you have enough, even if the last piece is bigger than what you still need?
5. What is the answer when the file runs out before `n`?

## Traps

- **Copying every slot.** Ask: "What does the count say about the slots the helper did not fill?" Let them run `six-of-eight-slots`.
- **Stopping at a short answer.** Ask: "Does a call that returns one character mean the file is over?" Let them run `orbit-exact-tail`.
- **Asking for more than the file holds.** Ask what the answer should be when n is bigger than the file. Let them run `single-letter-big-ask`.

## Prerequisites

- Loops with a stopping condition.
- Reading the return value of a helper, and using it to decide how much of a buffer to fill.
