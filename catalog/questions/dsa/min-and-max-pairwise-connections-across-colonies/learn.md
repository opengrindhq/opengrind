## Pattern

Greedy choice, then a formula. Work out what one more item costs in each group, find the cheapest and the dearest way to add items, then compute the final sizes directly.

## Key insight

A house joining a colony adds one landline for each house already there. So a colony offers the costs 0, 1, 2 and up, in that order. The fewest takes the `m` lowest costs, which keeps the sizes within one of each other. The most puts one house in each colony and all the rest into one of them.

## Questions that lead there

1. Show `question`. How many landlines would you save by moving one house out of the colony of four? Where would you put it?
2. Show `joining`, one house at a time. Before each new house, ask how many landlines it will add.
3. Why does the pile of boxes add up to every landline in the colony?
4. With three empty colonies, which boxes can the first three houses fill? What do they cost?
5. Where should the fourth house go if you want the fewest? And if you want the most?
6. Show `deal`, then step through it. At each step, ask for both costs before showing them.
7. On the left side, is there ever a free box cheaper than the one taken?
8. On the right side, why can't the first house of every colony go into the big one?
9. How tall is each column at the end? Could you have known that without placing any house?
10. Show `heights`, one part at a time. Before the second part, ask what happens to the house left over.

## Traps

- **Forgetting the houses left over.** Ask: "You gave every colony the same number. Did you place all the houses?" Let them run `uneven-four`, where it gives 4, not 8.
- **Putting every house left over into one colony.** Ask what the second one costs if it joins the same colony as the first. Let them run `uneven-four`, where it gives 9, not 8.
- **Leaving colonies empty for the most.** Ask how many houses the big colony can really hold. Let them run `example-1`, where all 7 houses together give 21, not 10.
- **Counting each pair twice, or a house with itself.** Ask how many landlines a colony of one house needs. Let them run `example-1`, where half of h × h, rounded down, for each colony gives 8 for the fewest, not 5.
- **A 32-bit total.** Let them run `max-one-colony`, where the answer is about 5 billion.

## Prerequisites

- Division with a remainder.
- Why `h` items have `h * (h - 1) / 2` pairs.
