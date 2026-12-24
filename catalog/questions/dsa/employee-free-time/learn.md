## Pattern

Merge intervals: put every block in one list by start time, then one walk that keeps the latest end so far. The gaps are the answer.

## Key insight

Read every worker's blocks together, by start time. When the next block starts after the latest end so far, every earlier block has ended and every later one starts further right. So that gap is free for everyone, for good.

## Questions that lead there

1. Show `question`. When is nobody busy? Why is one worker's break not enough?
2. With no cleverness at all, how would you find the free time? Show `mark-units`, then step through it.
3. What does that cost if the day is 100 million units long and holds only two blocks?
4. Show `open-gap` up to the first worker's break. Which part of the break is free for everyone, and who covers the rest?
5. Show the gap. Which blocks could still cover it, if we read them by start time?
6. So which one number do you need to remember about all the blocks you have read? Does it matter whose block it was?
7. Show `walk`, then step through it. Before each step, ask: does this block open a gap, or not?
8. At the block that lies inside the busy time, where should the busy time end?
9. When a block starts exactly where the busy time ends, is there any time between them?
10. What if we always copied the new block's end? Show `copied-end`, then step through it.

## Traps

- **Copying the new end.** Ask: "A short block sits inside a long one. Until when is somebody busy?" Let them run `nested-block`.
- **A gap between touching blocks.** Ask how long the gap from 3 to 3 is. Let them run `touching-blocks`.
- **Trusting one worker's break.** Ask whether another worker is busy then. Let them run `example-4`.
- **Counting the time before the first block or after the last.** Let them run `example-3`, where one block leaves nothing to return.
- **Marking every unit of time.** Ask how many units two far-apart blocks need. Let them run `far-apart-limits`.

## Prerequisites

- Sorting a list of pairs by their first value.
- One pass over a list that keeps a running maximum.
