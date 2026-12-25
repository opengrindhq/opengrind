## Pattern

Dynamic programming over the last value: for each value the array can end with, keep the fewest changes that reach it.

## Key insight

The past matters only through the last value. And when a value changes, only the smallest value in `arr2` above the last one is worth trying: it costs the same as any other and leaves the most room.

## Questions that lead there

1. Show `question`. Which value of `arr1` breaks the order, and what could you do about it?
2. What if you keep every value that fits? Show `keep-first`, then step through it. What did keeping the 2 cost later?
3. To place the next value, what do you need to know about the values before it?
4. Two ways end in the same last value. Which one can you forget?
5. From one last value, what are the moves for the next value? Show `every-fit`, then step through it.
6. How many tries is that when both arrays have 2,000 values?
7. The 5 can change to 2 or to 4. Show `room` up to the two choices. Which one would you pick, and why? Now show what can come next.
8. So how many moves does each last value need? Show `smallest-fit`, then step through it.
9. The way with no changes was a dead end at the last value. What would have happened if we had kept only that one?
10. How do you find the smallest value above the last one without reading all of `arr2`?

## Traps

- **Keeping whatever fits.** Ask what the next value needs after a large one is kept. Let them run `greedy-trap`.
- **Taking the first value that fits.** Ask which value in arr2 leaves the most room. Let them run `firstfit-trap`.
- **Starting the last value at 0.** Ask what happens to a 0 at the front of arr1. Let them run `zero-start`.
- **Allowing a value equal to the last one.** Ask what "strictly" rules out. Let them run `example-3`.

## Prerequisites

- A map from a key to its best count so far.
- Binary search on a sorted list, for the smallest value above a given one.
- Finding a small case that breaks a greedy rule.
