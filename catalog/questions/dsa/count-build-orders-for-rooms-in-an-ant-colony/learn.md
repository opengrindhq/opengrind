## Pattern

Counting orders on a tree: start from every line-up, and find the share that each node's rule keeps. The sizes come from one pass from the bottom up.

## Key insight

A room must be first among itself and every room below it. In a group of `k` rooms, that holds in one line-up of every `k`, whatever the other rooms do. So the answer is `n!` divided by every room's subtree size.

## Questions that lead there

1. Show `question`. Why does the second order break the rule? Which rooms could go second instead?
2. How would you count the orders with no cleverness at all? Show `every-order`, then step through it.
3. If 20 rooms are all joined to room 0, how many orders is that?
4. Forget the rule. In how many ways can 5 rooms be lined up? In what share of them is room 0 first?
5. Show `one-in-three` with every line-up. Rooms 3, 1 and 4 must obey what? How often is room 3 first of the three?
6. Does the place of room 2 change that share? Compare the rows, then show the ones that obey.
7. So what do you need to know about each room? Which room's number depends on which others?
8. In what order can you work them out, so nothing is added too early? Show `add-sizes`, then step through it.
9. What do you do with all the sizes? Show `divide`, then step through it.
10. Someone counts only the rooms joined directly. Show `children-only`. Which rooms does that miss?
11. The code holds only remainders. How do you divide by the product now?

## Traps

- **Counting only the rooms joined directly.** Ask which rooms wait for room 0 in a line of four. Let them run `four-chain`.
- **Adding sizes from the biggest room number down.** A room can be joined to a room with a larger number. Ask what happens when room 2 passes its size up before room 1 has joined it. Let them run `example-3`.
- **Dividing the two remainders.** It works while the numbers are small. Ask what is left of 19 factorial after the modulus. Let them run `twenty-star`.
- **Multiplying only the orders of each room's children.** Rooms from different branches can also mix. Ask where room 2 can go in `example-4`. Let them run `example-4`.
- **Recursing down the colony.** Ask how deep the calls go when the rooms form one line. Let them run `hundred-thousand-chain`.

## Prerequisites

- Factorials: why `n` things can be lined up in `n!` ways.
- Walking a tree level by level from its root.
- Remainders, and why a prime modulus lets you undo a multiplication.
