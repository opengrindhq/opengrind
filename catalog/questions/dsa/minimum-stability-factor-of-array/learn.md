## Pattern

Binary search on the answer: name a limit, count the fewest changes that keep to it with one greedy scan, and rule out every limit on one side of it.

## Key insight

A change is always a 1, and it breaks every window that holds it. So for one limit, change the last entry of the first good window that is still unbroken. The changes that fit one limit fit every bigger one, so one check settles a whole side.

## Questions that lead there

1. Show `question`. How long is the longest good slice now, and which number divides it?
2. You may overwrite one entry. Which value is best to write, and why?
3. Suppose I only ask that no good slice is longer than 2. Which windows do you have to look at?
4. The first window of three is good. Which of its entries would you change? Show `best-entry`, then step through it.
5. What do you do with the next window, if it already holds a changed entry?
6. How would you find the smallest limit with nothing cleverer? Show `scan-limits`, then step through it.
7. Limit 1 is over the budget. What does that tell you about limit 0? What if limit 3 fits?
8. Which limit should you check first? Show `halve-limits`, then step through it.
9. When `mid` fits, why does `hi` move onto it and not past it?
10. Reading a long window number by number is slow. What could you store before any check? Show `stored-gcds`, then step through it.
11. A window of three isn't a stored length. Which two blocks cover it, and why may they overlap? Show `two-blocks`, then step through it.

## Traps

- **Paying for each window.** Ask: "Can one changed entry break two windows?" Let them run `shared-change-trap`, where counting them apart gives 2.
- **Changing the first entry of the window.** Ask: "Which entry do the later windows also hold?" Let them run `double-trap`, where the first entry gives 3.
- **A window as long as the limit.** Ask: "Is a good slice of exactly the limit allowed?" Let them run `example-4`, where the shorter window gives 3.
- **Forgetting limit 0.** Ask: "Can there be no good slice left at all?" Let them run `change-all-to-zero`.
- **Reading every window in full.** Ask what happens when all the numbers are equal and nothing may change. Let them run `full-row`.

## Prerequisites

- The greatest common divisor, and how to compute it.
- Binary search on a sorted list.
- Greedy choices, and saying why the first choice is safe.
