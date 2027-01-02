## Pattern

Binary search on the answer: try a value, check whether it works, and rule out every value on one side of it.

## Key insight

If picks exist for one gap, the same picks suit every narrower gap. So the gaps split once, into those that fit and those that are too wide, and one check in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Pick one number in each range yourself. How far apart are your closest two?
2. Suppose I name a gap, such as 2. How would you check whether every two picks can be that far apart?
3. Which range should pick first, and which number? Why not a higher one?
4. Which number should the next range pick? Show `place-picks`, then step through it.
5. What tells you that a gap is too wide?
6. Why does that walk need the lowest start first? Could two ranges swap their picks?
7. With no cleverness at all, how would you find the widest gap that fits? What is the widest worth checking?
8. Show `try-each`, then step through it. How many gaps is that when the even share is two billion?
9. Gap 3 fits. Which other gaps do you now know about? What if gap 5 is too wide?
10. Which gap should you check first? Show `halve-gaps`, then step through it.
11. When the middle gap fits, why does `low` move onto it and not past it?

## Traps

- **Walking the ranges in the order given.** Ask: "What if the first range in the list is not the lowest one?" Let them run `unsorted-trap`.
- **Trusting the even share.** Ask: "Is there a range that holds the number the even share needs?" Let them run `mixed-overlaps`, where the even share says 3 and the answer is 2.
- **Picking the last pick plus the gap, whatever the range holds.** Ask: "What if the range only starts after that number?" Let them run `late-cluster`.
- **Rounding the middle down.** Ask: "If low is 0 and high is 1, which gap do you check, and what moves?" Let them run `all-same-ranges`, where that loop never ends.
- **Starting low at 1.** Ask: "Can two ranges be forced onto the same number?" Let them run `two-equal-points`, where the answer is 0.

## Prerequisites

- Sorting a list.
- Binary search on a sorted list.
