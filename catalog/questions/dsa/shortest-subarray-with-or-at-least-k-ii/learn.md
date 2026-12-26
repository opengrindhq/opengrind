## Pattern

A sliding window: a run that grows on the right and shrinks on the left. A count for each binary column gives its OR after a value is dropped.

## Key insight

Once a run is good, a later end only makes it longer, so its start is finished. Drop the left value and keep the rest. The OR alone can't say which ones survive the drop. A count of ones in each column can.

## Questions that lead there

1. Show `question`. Which of these rows, next to each other, give an OR of at least 5?
2. How would you find the shortest good run with no cleverness at all? Show `every-run`, then step through it.
3. Why can each walk stop at its first good run?
4. How many steps is that for 200,000 values when no run is good?
5. A run is good. Is there any reason to keep its start?
6. You drop the left value. Which ones leave the OR, and which ones stay? Can the OR alone tell you?
7. What would you write down for each column to know? Show `counts`, then step to where the 4 is dropped.
8. Step to the last value. One column now counts two. What happens to the OR if one of those rows is dropped?
9. The window is no longer good. Could a later start with the same end be good? Show `window`, then step through it.
10. How many times can one value be taken in, and how many times can it be dropped?

## Traps

- **An OR that never lets go.** Show the picture of an OR that never lets go, and ask which row in the window has the red one. Let them run `stale-bits-trap`.
- **Clearing every one of the dropped value.** Ask: "Does another value in the window have that one too?" Let them run `typical-pair`.
- **Adding instead of OR-ing.** Ask: "What is one OR one, and what is one plus one?" Let them run `sum-trap`.
- **Dropping from an empty window.** When k is zero, every window is good, even an empty one. Ask what stops the loop. Let them run `zero-k`.

## Prerequisites

- Bitwise OR, and reading one binary digit of a number.
- Arrays and positions counted from zero.
