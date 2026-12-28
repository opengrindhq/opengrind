## Pattern

A fixed-length sliding window over a ranking that is kept up to date, with a Fenwick tree that adds up its lowest part.

## Key insight

A slide changes the count of at most two values, so only two pairs move in the ranking. Every pair of copies and value can get a fixed place in advance. Then the answer is the sum of all live pairs minus the lowest ones.

## Questions that lead there

1. Show `question`. The first window has three values that appear once. Which of them is kept, and why?
2. How would you answer every window with no cleverness at all? Show `sort-each-window`, then step through it.
3. When the window slides one place, how many values change their count? By how much?
4. So how much of the sorted ranking really changes?
5. Suppose you knew every pair of copies and value that will ever come up. How many can there be? Think about what each new number adds.
6. If every pair has a fixed place, what do you need to remember about the current window? Show `live-pairs`, then step through it.
7. The sum of all live pairs is easy to keep. What do you take away from it to get the answer?
8. Finding the lowest live pairs one place at a time is slow. What could you store for a group of places? Show `blocks`.
9. When one pair goes live, which blocks change?
10. You need the two lowest live pairs, and a block of four places holds three. What now? Show `walk-down`, then step through it.
11. What does one slide cost now? Does that depend on `k`?

## Traps

- **Keeping the smaller value on a tie.** Ask: "Two values appear equally often. Which one does the question keep?" Let them run `tie-bigger-wins`.
- **Ranking by value before copies.** Ask: "The window is 5, 1, 1 and we keep one value. Which one?" Let them run `example-2`.
- **Leaving the old pair live.** Ask: "A 6 just left. Which pair was true before, and is it still true?" Let them run `example-4`.
- **Adding each kept value once.** Every copy counts, so a pair is worth copies times value. Let them run `all-equal`.
- **Skipping a block that fits exactly.** Ask: "We need two, and the block holds two. Is any of them one too many?" Let them run `example-1`.
- **A 32-bit sum.** Ask how big one window's sum can get. Let them run `large-wide-values`.

## Prerequisites

- A fixed-length window: one number comes in, one goes out.
- Counting copies of a value, and sorting pairs by two keys.
- Powers of two, for the sizes of the blocks.
