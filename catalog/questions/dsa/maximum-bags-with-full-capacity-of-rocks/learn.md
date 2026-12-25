## Pattern

A greedy choice after sorting: pay the lowest costs first, because every full bag counts the same.

## Key insight

A bag costs its gap: its capacity minus the rocks already in it. The k smallest gaps need no more rocks than any other k gaps. So if they don't fit, no group of k bags does.

## Questions that lead there

1. Show `question`. What does it cost, in rocks, to finish one bag? What about a bag that is full from the start?
2. What happens if you just take the bags as listed? Show `listed-order`, then step through it.
3. Which bag used up the rocks, and what else could they have filled?
4. So which bag would you fill first, and why does that leave you best off? Show `scan`, then step through it.
5. How many looks did the grid count? What would 50,000 bags take?
6. Does filling one bag change any other bag's gap? What does that let you do once, at the start?
7. Show `walk`, then step through it. When a gap is too big, what do you know about every later one?
8. Could some other group of bags, one bag larger, still fit?

## Traps

- **Taking bags in the order listed.** Ask: "What if the first bag needs all your rocks?" Let them run `index-order-trap`.
- **Filling the largest gap first.** Ask: "Would you rather fill one big bag or two small ones?" Let them run `largest-first-trap`.
- **Stopping at the first listed bag that doesn't fit, without sorting.** Ask what could still come later. Let them run `mixed-gaps`.
- **Needing more rocks than the gap.** Ask whether exactly enough is enough. Let them run `single-bag`.
- **Not counting bags that are full from the start.** Let them run `already-full`.

## Prerequisites

- Sorting a list of numbers.
- Comparing the cost of two groups of the same size.
