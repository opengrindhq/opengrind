## Pattern

Packing whole groups into a fixed floor area, in two passes where the second pass uses the space the first leaves.

## Key insight

Count the whole prime batches first, take their area off the floor, then count the whole non-prime batches in what is left. Each category's items are its batch count times the number of types in that category.

## Questions that lead there

1. In the example, what floor area does one prime batch take? Add the prime unit areas together.
2. With 67 square metres, how many whole prime batches fit, and how much floor is left after them?
3. Does the non-prime count come out the same if you start from all 67 square metres, or from what is left?
4. If the floor were only 9 square metres, what would the prime line show? Does the non-prime line still need a row?
5. One prime batch holds one item of each prime type. How many items does that make in the example?
6. Once each category has a batch count, what turns that count into the number of items?
7. Why must the prime count be settled before the non-prime count can be right?

## Traps

- **Full floor for non-prime.** They count non-prime batches from the whole floor. Ask: after three prime batches of 10 in a floor of 37, how much floor is still free for non-prime? Run `leftover-area`.
- **Dropped empty row.** They leave out a category when no batch fits. Ask: if the prime batches use up the whole floor, what should the non-prime line say? Run `nonprime-no-batch`.
- **Batches read as items.** They report the batch count. Ask: how many individual items does one prime batch hold when it has two types? Run `exact-fit`.
- **Part batches.** They count a batch that does not fit completely. Ask: with twenty-five square metres and a prime batch of ten, how many whole prime batches fit? Run `partial-batch`.

## Prerequisites

- Summing a column per group with GROUP BY.
- How SQLite divides two whole numbers and what happens to the remainder.
- Reusing one computed value in a later step with WITH or a subquery.
- Ordering a result with a sort key and UNION ALL.
