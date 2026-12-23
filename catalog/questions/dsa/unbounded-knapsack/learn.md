## Pattern

Dynamic programming over capacity. Find the best value for each size of bag, from small to large, and reuse the smaller answers.

## Key insight

The best value for a bag is the last item's value plus the best value for the room it leaves. That smaller bag is already solved. It may hold the same item, so copies cost nothing extra.

## Questions that lead there

1. Show `question`. What may go in the bag, and how often?
2. Which item would you put in first, and why? Show `gap` and step through it. What went wrong with that plan?
3. If no item is a safe first pick, what do you have to try?
4. After the first pick, what question is left?
5. Show `tries` and step through it. At each step, what does the room left hold, and what does this item add? Which room is worked out twice? What does that suggest?
6. Does the most that 2 units can hold depend on how we came to have 2 units left?
7. Show `order` and step through it. Which boxes does each new box read? Why are they always final by then?
8. Stop at box 4. What does box 2 already hold? Why may the same item go in again?
9. What does a box hold when nothing fits, or when a unit stays empty?

## Traps

- **Using each item once.** Ask: "Can the bag hold two copies of the same item?" Let them run `reuse-needed`.
- **Best value for its weight first.** Ask: "What fills the room left over?" Let them run `ratio-greedy-trap`.
- **Most valuable item first.** Ask: "What could go in the same room as that heavy item?" Let them run `value-greedy-trap`.
- **Counting only full bags.** A bag may have a gap. Let them run `example-2`, where the last unit stays empty.
- **Nothing fits.** Ask: "What is an empty bag worth?" Let them run `nothing-fits`.

## Prerequisites

- Recursion: solving a problem through a smaller one of the same kind.
- Filling a list from left to right using earlier entries.
- Finding a small example where a greedy choice fails.
