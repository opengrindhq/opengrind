## Pattern

Sort by start, then one walk that keeps a single block open.

## Key insight

Covered days can be counted a block at a time, from the block's two ends. In order of start, a meeting that starts after the block's end shows that the block is finished: every later meeting starts there or after. So blocks never share a day, and each covered day counts once.

## Questions that lead there

1. Show `question`. Which days are free, and how did you find them?
2. How would you do that with the simplest code you can think of? Show `mark`, then step through it.
3. What does that cost when a meeting is a billion days long?
4. How many days does one meeting cover, from its two ends alone? Could we just add those up? Show `lengths`, then step through it.
5. Show `gap` up to the bars. Reading from the left, which meeting do we want first?
6. Show the empty stretch. Can a meeting still to come cover a day before it?
7. So when is a block finished, and how many days does it hold? Show the blocks.
8. Show `walk`, then step through it. Before each step, ask: does this meeting join the block, or open a new one?
9. Which block has not been counted when the last meeting is done?
10. What if a meeting that joins ends before the block does? Show `shrink`, then step through it.

## Traps

- **Adding up the lengths.** Ask what happens to a day that two meetings share. Let them run `overlap-sum`.
- **Copying the new end.** A short meeting inside a long one must not cut the block back. Let them run `nested-meetings`.
- **Skipping the sort.** Ask what the walk does when an earlier meeting comes later in the list. Let them run `unsorted-starts`.
- **Forgetting the last block.** Nothing comes after it to finish it. Let them run `fully-booked`.
- **Opening a new block on a shared day.** With `>=` in place of `>`, day 4 counts twice. Let them run `touching-ends`.

## Prerequisites

- Sorting a list of pairs by their first value.
- Counting the days from one day to another, both ends included.
- A set, which keeps each value only once.
