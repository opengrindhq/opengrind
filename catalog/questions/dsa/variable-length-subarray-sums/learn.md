## Pattern

Prefix sums: store the sum of everything before each position once, then get any window's sum with one subtraction.

## Key insight

The stored sum up to position `i` holds the window and everything before it. The part before it is a stored sum too. Take it away and only the window is left.

## Questions that lead there

1. Show `question`. The value at position 2 is 1. Which positions are in its window?
2. At position 1 the value is 2. Where would that window start, and where does it really start?
3. What is the plainest way to get the answer? Show `windows`, then step through it. How many times was the first value added?
4. If the list had `n` values and every window reached the front, about how many additions is that?
5. Suppose you know the sum of the first three values and the sum of the first one. What is the sum of positions 1 and 2?
6. How would you work out the sum of everything before each position in one pass? Show `build`, then step through it. What does each new entry reuse?
7. Why does `prefix` start with a 0, and why is it one entry longer than the list?
8. For the window that ends at position 2, which stored sum holds too much, and which one do you take away? Show `subtract`, then step through it.
9. When a window starts at position 0, what is taken away?
10. A window reaches back 1 step. How many values does it hold? Show `one-late`, then step through it.
11. What do the two passes cost together, in time and in space?

## Traps

- **Starting one step late.** Ask: "How many values does a window hold if it reaches back one step?" Let them run `two-ones`: it gives 2, not 3.
- **Forgetting to stop at position 0.** Ask: "The value is bigger than the position. Where does the window start?" Let them run `example-2`: at position 1, `i - nums[i]` is -1.
- **Leaving out position i.** Ask: "Which stored sum includes the value at position i?" Let them run `one-big-value`: `prefix[i]` gives 0.
- **Moving the start only forward.** Ask: "Can a later window start further back than an earlier one?" Let them run `short-values-at-end`: the last window goes back to position 0.

## Prerequisites

- Arrays and positions that count from 0.
- One pass over a list to build a second list.
- Taking the larger of two numbers, to keep a start from going below 0.
