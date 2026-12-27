## Pattern

A running count over a stream: keep one number that sums up the past, and start it again when the past stops mattering.

## Key insight

A number that isn't the target spoils every window that holds it. So nothing before it can help a later call. The count of matches in a row, ending at the newest number, is all we need to keep.

## Questions that lead there

1. Show `question`. When the last number arrives, which numbers decide the answer?
2. How would you answer one call with no cleverness at all? Show `check-window`, then step through it.
3. Two calls in a row both check their last k numbers. How many of those numbers are new?
4. How much reading is that for 100,000 calls with a k of 50,000?
5. Go back to the 9 in `check-window`. How many calls does it spoil, and when does it stop?
6. Once the 9 has arrived, can the 4s before it ever be part of a window that is all 4s? Why not?
7. So what is the least you could remember between calls? What happens to it when a 4 arrives, and when a 9 does?
8. Show `count-in-a-row`, then step through it. Before each step, say what the count will be.
9. The count reaches 4 while k is 3. Is the answer still true? Why?
10. What if the count never went back? Show `count-never-restarts`, then step to its last call.

## Traps

- **Counting every match in the stream.** Ask whether the matches are next to each other. Let them run `trap-total-not-streak`.
- **Going back to 1 instead of 0.** Ask how many matches end at a number that isn't a match. Let them run `single-call-k1`.
- **Answering true only when the count equals k.** Ask what the next match does to the count and to the answer. Let them run `all-equal-stream`.
- **Checking the last k numbers before k have arrived.** This one belongs to the list version. Ask what a short list of matches should answer. Let them run `k-larger-than-stream`.

## Prerequisites

- A class that keeps a value between method calls.
- Reading the last few items of a list.
