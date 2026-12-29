## Pattern

Dynamic programming over subsets: work out the fewest operations for every set of numbers still here, each leftover before the sets that need it.

## Key insight

The cost of finishing depends only on which numbers are left, not on how the others went. Some group has to take the first number, and the order of operations doesn't change the count. So only the groups with the first number need a try.

## Questions that lead there

1. Show `question`. Which groups of these numbers could go in one operation?
2. Is it always right to remove the biggest group you can? Show `biggest-first`, then step through it. What did the 3 need that the first group took?
3. How would you be sure to find the fewest operations? How many ways are there to split twelve numbers into groups?
4. Before any choosing, which sets are allowed at all? Show `group-sums`, then step through it. Where does each blue sum come from?
5. What is the sum for 0 on its own, and is that a power of 2?
6. Two people remove different groups but have the same numbers left. Can the rest of the work cost them different amounts?
7. Take one set and look at its first number. Does some group have to take it? Does it matter if that group goes first?
8. Show `every-set`. Why are only some of the boxes open? Then step through it, and before each step ask what the numbers left over cost.
9. One top box says ∞. What does that do to a try that leaves this set behind?
10. How would you store a set of numbers so that you can look its answer up quickly?
11. Each number is gone, in the group, or left over. What does that say about the number of tries?

## Traps

- **Always removing the biggest group.** Ask what the numbers left behind can still do. Let them run `biggest-first-trap`: the rule gives -1, and the answer is 2.
- **Counting 0 as a power of 2.** The usual bit test also passes for 0. Let them run `zeros-only`: it gives 1, and the answer is -1.
- **Adding the numbers, not their squares.** Let them run `example-1`: 1 + 3 = 4 looks allowed, so it gives 2, and the answer is -1.
- **Stopping before the first number alone is tried.** The loop over the other numbers must also try none of them. Let them run `example-2`: it gives -1, and the answer is 2.
- **Working from the largest set down.** The leftovers are looked up before they are worked out. Let them run `example-2`: it gives -1, and the answer is 2.
- **Returning the "can't be cleared" value itself.** Ask what the caller expects when no split works. Let them run `example-1`, where the answer is -1.

## Prerequisites

- Powers of 2 and how they look in binary.
- Dynamic programming with a table that is filled from small cases to large ones.
- The bit operations and, or, exclusive or, and shift.
