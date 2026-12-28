## Pattern

Two pointers from opposite ends of a sorted order, read out of a rotated list by starting at its smallest value.

## Key insight

A rotated sorted list is still sorted if you start at its smallest value and wrap past the end. In that order, adding the smallest and the largest value still in play always finishes one of them.

## Questions that lead there

1. Show `question`. Which two positions work here?
2. How would you find the pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 10,000 values? What does one wrong sum rule out?
4. Suppose the list were sorted. Add the smallest and the largest value, and the sum is too big. Which of the two is finished, and why?
5. Does that still hold for the first and last value of this list? Show `ends-as-given`, then step through it. Which step loses the pair?
6. Look at the list as columns. Where does it stop climbing? Show `find-smallest`, then step through it.
7. Start at the smallest value and wrap past the end. What order do the values come in?
8. How do you turn "three steps from the smallest" into a position without moving anything?
9. Show `walk-in`, then step through it. At each step, which pairs does one sum cross out?
10. When should the walk stop? Show `no-pair`, then step through it.

## Traps

- **Walking in from the ends of the list as given.** Ask whether the first value is the smallest. Let them run `rotate-trap`.
- **Forgetting to wrap.** Ask which position comes after the last one. Let them run `example-1`: without the remainder, the high position is past the end of the list.
- **Searching only from the smallest value to the end.** Ask whether a pair can have one value on each side of the fall. Let them run `one-step-rotation`.
- **Pairing a value with itself.** Ask what the walk should do when one value is left. Let them run `example-2` with a loop that goes on while the two positions are equal.
- **Moving the wrong one.** Ask what the next sum must be if this one is too big. Let them run `example-4`.

## Prerequisites

- Sorted lists, and what a larger or smaller value does to a sum.
- Finding the smallest value in one pass.
- The remainder of a division, used to wrap a position back to the front.
