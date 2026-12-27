## Pattern

One pass that measures the rising stretch ending at each value, then two lookups for each start. The standard name for these numbers is run lengths.

## Key insight

A window of `k` values rises exactly when the stretch at its last value is at least `k`. Each stretch comes from the one before it with a single comparison.

## Questions that lead there

1. Show `question`. Does the first window rise? Does the second? Where does the second have to start?
2. How would you answer with no cleverness at all? How many values does one start read?
3. Move the start one place to the right. Which comparisons do you make again?
4. You stand on a value and know how many values the stretch ending just before it holds. What can the next value do to that number?
5. What is the number when the next value is equal, or smaller? Show `measure`, then step through it.
6. Look at a window's last value. Its stretch is at least `k`. What does that say about the whole window?
7. The stretch is shorter than `k`. Where did it begin, and which step inside the window did not rise?
8. Which two numbers does one start need? Show `every-start`, then step through it. Why is the answer false when every row has a green window?
9. What if the stretch is longer than the window? Show `both-rise`, then step through it. Why "at least `k`" and not "exactly `k`"?
10. Which start is the last one with room for both windows?
11. What if two neighbours are equal? Show `equal-let-through`, then step through it.
12. What is the answer when `k` is 1, and does the code need a special case?

## Traps

- **Letting equal values through.** Ask whether 9, 9 rises. Let them run `early-drop`.
- **Asking for exactly k.** A longer stretch still covers the window. Let them run `rising-eight`.
- **Stopping one start early.** Ask for the last start in a list of 8 values with windows of 4. Let them run `rising-eight`.
- **Taking any two windows that rise.** The second must start right after the first ends, so an overlap or a gap doesn't count. Let them run `limit-pair-run`.
- **Starting a new stretch at 0.** A value alone is a stretch of 1. Let them run `two-numbers-k-one`.

## Prerequisites

- Reading a list with an index and comparing neighbours.
- Filling a second list from left to right, each number from the one before it.
