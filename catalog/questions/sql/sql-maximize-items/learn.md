## Pattern

A result built in named steps, where a later step needs a number an earlier one worked out: size each group, fill with the first group, then fill what is left with the second.

## Key insight

Measure one batch of each category: its area and its number of types. Count whole prime batches on the full floor and take their area off. Count whole non-prime batches on what is left. Items are batches times types, and a category where nothing fits still gets a row with 0.

## Questions that lead there

1. How much floor is there, and what does one row of `item_types` stand for? (picture: floor-and-types)
2. If a batch holds one item of every prime type, how much floor does it take, and how many items are in it? (picture: one-batch)
3. Lay prime batches along the floor one after another. Which is the first one that doesn't fit, and why? (picture: prime-first)
4. Which single calculation gives that count, and how much floor is left after it? (picture: prime-first)
5. What would it mean to keep the fraction in that count? What happens to the floor left for non-prime? (picture: part-batch)
6. How much floor may the non-prime batches use? What goes wrong if you count them from the whole floor? (picture: whose-floor)
7. You have batches for each category. What did the question ask for, and how do you get there? (picture: items)
8. If prime fills the whole floor, what should the non-prime row show? (picture: empty-category)
9. The two rows are stacked, and prime must come first. What can you sort by? (picture: empty-category)

## Traps

- **Non-prime counted from the whole floor.** Both categories then stand on the same floor. Ask: "How much floor is free once the prime batches are in place?" Let them run `leftover-area`.
- **Batches given as items.** The count stops one step early. Ask: "How many items does one prime batch hold when there are two prime types?" Let them run `exact-fit`.
- **Part of a batch counted.** The division keeps its fraction, so stock that doesn't fit is counted. Ask: "What happens to the last batch when only half of it fits?" Let them run `partial-batch`.
- **The empty category dropped.** A category with no batch loses its row. Ask: "What should the non-prime row show when prime uses the whole floor?" Let them run `nonprime-no-batch`.

## Prerequisites

- Grouping rows, with a sum and a count for each group.
- What SQLite does with the remainder when it divides two whole numbers.
- Naming a step with WITH and reading it in a later step.
- Stacking two results with UNION ALL, and why the order then needs an ORDER BY.
