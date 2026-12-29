## Pattern

A subset-sum table where each item is used zero, one or two times, then one pass that pairs every base with every sum.

## Key insight

Only the sum of the toppings matters, not which toppings made it, so each sum is kept once. A sum above the target plus the distance of the closest plain base can never win.

## Questions that lead there

1. Show `question`. What is the cheapest dessert here, and how far is it from the target?
2. For one topping, how many choices do you have? What about two toppings together?
3. How would you compare every dessert, with no cleverness? Show `every-count`, then step through it.
4. A dessert already costs more than the target. Can another topping help it?
5. The total 5 came up twice. Which two mixes made it, and does the difference matter later?
6. How many mixes could ten toppings make for one base?
7. If only the sum matters, what would you write down after each topping? Show `sums` at its start.
8. Base 7 alone is 1 away from 6. Which totals can you stop caring about? So how large a topping sum is worth marking?
9. Step through `sums`. Why does each topping get a new row?
10. The last row is ready. What is left to do for each base? Show `pairs`, then step through it.
11. Two totals are equally close. Which one do you keep, and where does the code say so?

## Traps

- **One helping only.** Each topping can be taken twice. Ask which counts are allowed, then let them run `second-helping`.
- **Keeping the higher total on a tie.** Let them run `tie-lower-wins`.
- **Keeping whichever total came first on a tie.** The lower one may arrive later, from another base. Let them run `lower-comes-later`.
- **Capping the sums at the target.** Ask whether the best dessert can cost more than the target. Let them run `dear-topping`.
- **Marking into the row being read.** The topping is then added to its own marks. Ask how many times it was taken, and let them run `tie-by-base`.
- **Using only the base closest to the target.** Another base with toppings may land closer. Let them run `mixed-costs`.

## Prerequisites

- Recursion that branches on a few choices.
- Arrays of true and false values, indexed by a number.
- Absolute difference.
