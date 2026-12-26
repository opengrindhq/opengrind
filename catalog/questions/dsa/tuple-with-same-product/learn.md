## Pattern

Hash map counting: put the pairs into groups by their product, then count the tuples each group makes.

## Key insight

A good tuple is two different pairs with the same product. A product with k pairs has k choices for the first pair and k − 1 for the second. Each pair can be written two ways round. So that product gives 4 × k × (k − 1) tuples.

## Questions that lead there

1. Show `question`. How would you find every good tuple with no cleverness at all?
2. How many choices of four positions is that for 1,000 numbers?
3. Show `eight-orders`. In how many orders do 1, 6, 2 and 3 make a good tuple? Step through it to check.
4. What must be true of two pairs for them to make a good tuple?
5. Can two different pairs with the same product share a number?
6. What if three pairs share a product? Show `three-pairs`, then step through it.
7. With k pairs, how many choices are there for the first pair, and then for the second?
8. So what is the least you need to remember about the pairs you have met?
9. Show `tally`, then step through it. What happens when 6 turns up a second time?
10. Why does a product with only one pair add nothing?

## Traps

- **Forgetting which pair comes first.** Ask: "If the two pairs swap sides, is that a new tuple?" Let them run `two-matching-pairs`.
- **Forgetting the order inside a pair.** Ask: "Can 2 and 16 trade places inside their pair?" Let them run `two-matching-pairs`.
- **Adding 8 for every product that repeats.** Ask: "What if a third pair has the same product?" Let them run `three-matching-pairs`.

## Prerequisites

- Looping over every pair of positions in a list.
- Counting with a dictionary or hash map.
