## Pattern

Dynamic programming on a sorted list: the best answer ending at each value extends the best answer ending at an earlier one, with a link kept to rebuild it.

## Key insight

Divisibility passes along: if a divides b and b divides c, then a divides c. So a bigger value can join a valid set exactly when the set's biggest value divides it. Sort, and the largest set ending at each value comes from the sets to its left.

## Questions that lead there

1. Show `question`. Which numbers can go with 40? Can 4 and 5 be in the same set?
2. With no cleverness, how would you find the largest valid set? How many subsets do 1,000 numbers have?
3. 2 divides 4, and 4 divides 20. Do you need to check 2 against 20?
4. So if a valid set's biggest value is 4, what must be true of a bigger number for it to join?
5. What order would you put the numbers in, so everything that can divide a value has already been seen?
6. What is the largest set that ends at a given value? Which earlier answers does it need?
7. Show `ending-here`, then step through it. Before each step, ask which smaller values divide the purple one, and which of their sets it should join. Why does 20 join 4 and not 5?
8. Where does the answer end? Is it at the biggest value?
9. The sizes give only a count. What did we keep that gives the set back? Show `walk-back`, then step through it.

## Traps

- **Taking each value that fits.** Ask whether taking a small value early can shut out a larger set. Show greedy and step through it. Let them run `mixed-chains`.
- **Forgetting to sort.** Ask what happens when a number's divisors come after it in the list. Let them run `halving-chain`.
- **Ending at the biggest value.** Ask whether the best set has to hold the biggest number. Let them run `largest-left-out`.
- **Joining the closest divisor.** Ask whether the biggest divisor always has the largest set. Let them run `example-4`.

## Prerequisites

- Division with remainder, and what it means for one number to divide another.
- Sorting a list, and nested loops over it.
