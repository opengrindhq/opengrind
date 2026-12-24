## Pattern

Binary search on the answer: try a value, check whether it works, and rule out every value on one side of it.

## Key insight

If all the balls fit with one gap, the same balls suit every narrower gap. So the gaps split once, into those that fit and those that are too wide, and one try in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Put 3 balls in the baskets yourself. How far apart are your closest two?
2. Suppose I name a gap, such as 3. How would you check whether all the balls fit?
3. Where should the first ball go, and why not further right?
4. Which basket should the next ball take? Show `place-balls`, then step through it.
5. Why does that walk need the baskets from left to right?
6. With no cleverness at all, how would you find the widest gap that fits? Show `try-each`, then step through it.
7. How many gaps is that when the baskets are a billion apart?
8. Gap 3 fits. Which other gaps do you now know about? What if gap 5 is too wide?
9. What is the narrowest gap worth trying, and the widest?
10. Which gap should you try first? Show `halve-gaps`, then step through it.
11. When `mid` fits, why does `low` move onto `mid` and not past it?

## Traps

- **Walking the baskets in the order given.** Ask: "What if the first basket in the list is not the leftmost one?" Let them run `scattered-four`.
- **Asking for more than the gap.** Ask: "If two balls are exactly the gap apart, is that allowed?" Let them run `gap-exact`.
- **Sharing the shelf evenly.** Ask: "Is there a basket where the even share needs one?" Let them run `example-4`, where the even share says 4.
- **Rounding the middle down.** Ask: "If low is 5 and high is 6, which gap do you try, and what moves?" Let them run `two-bins`, where that loop never ends.

## Prerequisites

- Sorting a list.
- Binary search on a sorted list.
