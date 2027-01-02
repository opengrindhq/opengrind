## Pattern

Pairs that share positions link them into groups. Find the groups first, then count what each group holds.

## Key insight

Positions linked by swaps, directly or through others, can hold their values in any order. So a target value can be matched exactly when its group still has an unused copy of it. Union-find gives the groups without making a single swap.

## Questions that lead there

1. Show `question`. Take the swap between positions 1 and 3 alone. What does it fix?
2. Can the 20 at position 2 ever reach position 4? Can the 60 at position 5 go anywhere?
3. How could you find the answer with no cleverness at all? Show `every-order`, then step through it.
4. How many orders would ten linked positions with different values have?
5. In `every-order`, no swap joins positions 2 and 4. Which positions did the 20 still visit? What does that say about linked positions?
6. So what do you need to know about the swaps, if not which ones to make?
7. How do you find the groups when the swaps come one at a time? Show `join`, then step through it.
8. On the last step of `join`, position 0 is not a root. Why is it 2, its root, that gets joined to 4?
9. Once you know the groups, what do you need to know about the source values in each one?
10. Two positions of one group want the same value, and the group has one copy. What happens? Show `spend`, then step through it.
11. Positions 4 and 5 both miss out. Is it for the same reason?

## Traps

- **Keeping a set of values for each group.** Ask how many positions one copy can fill. Let them run `duplicate-pool-trap`.
- **Counting copies over the whole array.** Ask which swap could carry a value from one group to another. Let them run `two-islands`.
- **Linking the two positions, not their roots.** Ask what happens to position 2 when position 0 gets a second parent. Let them run `example-4`.
- **Going through the swaps once, swapping only when it helps.** Ask whether a value may need several swaps to get home. Let them run `cycle-of-swaps`.

## Prerequisites

- Following a chain of parents until it stops at a root.
- Counting how often each value appears with a hash map.
