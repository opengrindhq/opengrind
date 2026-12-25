## Pattern

A sliding window with a bit mask. The window is always a nice run, and one number holds the bits of all its values.

## Key insight

In a nice run, each binary place has a 1 in at most one value. So one number can hold the bits of the whole run. Taking a value's bits out of it can't remove a bit that another value in the run has.

## Questions that lead there

1. Show `question`. When do two of these rows clash? Do they have to be next to each other?
2. How would you find the longest nice run with no cleverness at all? Show `every-run`, then step through it.
3. How many runs is that for 100,000 values?
4. Look at a crossed-out cell. Can a longer run from the same start be nice?
5. In a nice run, how many ones can one column hold? So what could you write down in place of all its rows?
6. Show `used-bits` and step until the 4 arrives. How does one look at `used` tell you that it clashes?
7. Which value has to leave first, and why can't we take one from the middle?
8. When the 6 leaves, why is it safe to clear its ones in `used`? What if two rows in the window had a one in the same column?
9. Step to where the 10 arrives. Is dropping one value enough?
10. Show `window`, then step through it. Why does no run in a settled column need another look?
11. How many times can one value join the window, and how many times can it leave?

## Traps

- **Dropping only one value.** Ask: "Does the new value fit now, or does it still clash with another one?" Let them run `mixed-long`.
- **Restarting the window at the new value.** Ask which of the earlier values still fit beside it. Let them run `reset-trap`.
- **Checking only the value just before.** Ask whether two values with another one between them can clash. Let them run `neighbour-trap`.
- **Taking the new value's bits out, and not the leftmost value's.** Ask whose bits leave when the left end moves. Let them run `sliding-run`.

## Prerequisites

- Binary numbers, and what bitwise AND, OR and XOR do to one column.
- A single pass over an array with two indices.
