## Pattern

Sort the values, then slide a window: add values at the high end one at a time, and drop the low ones that no longer fit.

## Key insight

Only the largest and the smallest chosen values matter, so in sorted order a best choice is a run of neighbours. A value too low for the newest one is too low for every later one. So the start of the run never moves back.

## Questions that lead there

1. Show `question`. What must be true of any two elements you choose?
2. If you choose a group, do you have to check every two of its values? Which two are enough?
3. Say one element is the largest you choose. Which other elements can join it?
4. Show `each-largest`, then step through it. Why is it enough to try every element as the largest?
5. How many elements does each step look at? What is that for 100,000 elements?
6. Show `side-by-side` up to the value between the ends. The chosen values are scattered. What order would put them together? Now show the sorted row.
7. So what are you looking for in the sorted list?
8. Add the sorted values one at a time. When does the lowest value of the run have to go?
9. Could a dropped value ever fit again with a later, higher value?
10. Show `slide`, then step through it. What does a crossed cell mean?
11. There is a loop inside a loop. How many values can be dropped in total?

## Traps

- **Forgetting to sort.** Ask: "Is the first value of your run always its smallest?" Let them run `unsorted-trap`, then show the picture of it and step through it.
- **Comparing only neighbours.** Ask: "If each step up is small, is the whole climb small too?" Let them run `rising-run`.
- **Refusing a difference of exactly 5.** Ask: "Can 1 and 6 both be chosen?" Let them run `two-apart-exact`.

## Prerequisites

- Sorting a list and reading it in order.
- A pass over a list with two indices that both move forward.
