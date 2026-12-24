## Pattern

Dynamic programming along the values: add up the copies of each value, then take or skip each value in order.

## Key insight

Equal numbers never delete each other, so all copies of a value are picked or lost together. That turns the list into a line of values, each with its points. Taking a value rules out only the value beside it, so each best total needs only the two before it.

## Questions that lead there

1. Show `question`. If you pick a 5, which numbers go? Which stay?
2. Would you pick the biggest number first? Show `biggest-first`, then step through it. What did the second pick cost?
3. When you pick one copy of a value, can anything later delete the other copies? So how many of them should you pick?
4. Then the choice is only which values to keep. When can two values not be kept together? Show `every-set`, then step through it.
5. How many sets are there with one more value? With thousands of values?
6. If all copies go together, what is each value worth? Show `piles`, then step through it. Before each step, ask which box grows and by how much.
7. Which boxes does picking a box empty? What does an empty box between two values do for them?
8. Now walk the values from the smallest. If you skip this value, what is the best total? If you take it, which earlier total can you add to?
9. Show `walk`, then step through it. Before each step, ask what the two arrows will bring and which one wins.
10. Which old totals are never needed again? How many do you have to keep?

## Traps

- **Picking the biggest number first.** Ask what the 2 deletes, and what those numbers would have earned. Let them run `trap-biggest-first`.
- **Walking the ordered numbers, not the values.** Ask whether two copies of the same number delete each other. Let them run `trap-positions`.
- **Leaving out the empty boxes.** Ask whether 2 and 4 delete each other. Let them run `gap-pair`.
- **Stopping one short of the biggest value.** Ask which value the loop visits last. Let them run `lone-top`.
- **Changing the total one back first.** The total two back then copies the new one, and values one apart both earn. Let them run `neighbours-pair`.

## Prerequisites

- Adding up numbers in a list indexed by value.
- Filling a list from left to right using earlier entries.
