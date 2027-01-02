## Pattern

Count how many items have each cost, then try every total and work out the packages from the counts.

## Key insight

Once the total is fixed, each cost has exactly one partner cost. So the groups never share an item, and each group's packages come straight from two counts.

## Questions that lead there

1. Show `question`. What must be the same for every package, and who decides it?
2. What is the smallest total worth trying? What is the largest, if a package holds at most two items?
3. Suppose the total is fixed. Which items need no partner? What must the partner of any other item cost?
4. Show `item-by-item`, then step through it. Which total wins, and which packages does it make?
5. At total 5, what do the 3s search for? What is wasteful about that?
6. If you knew only how many items have each cost, could you still count the packages? Show `by-cost` and step to the first pair.
7. What if the two costs of a pair are the same? Stop on the second count for total 4, then on total 6.
8. At total 3, could the single items and the pairs fight over an item? Why not?
9. What happens to the zeros when the total is 2, in the list 0, 2, 2, 0? Show `zeros`, then step through it.

## Traps

- **Counting only pairs.** An item that costs the total is a package alone. Let them run `alone-and-pair`: the answer is 3, and pairs alone give 1.
- **Pairing a zero with an item that fits alone.** That item is then counted twice. Let them run `two-zeros`: the answer is 2, and this mistake gives 4.
- **Stopping at the largest cost.** Two items can add up to more than any one item. Let them run `above-largest`: the answer is 2, with total 9, and this mistake gives 1.
- **Counting each pair from both sides.** 1 with 6 and 6 with 1 are the same package. Let them run `example-1`: the answer is 3, and this mistake gives 6.

## Prerequisites

- Counting values with a hash map.
- Looping over a range of possible answers and keeping the best.
