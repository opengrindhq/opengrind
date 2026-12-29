## Pattern

Walk every start down one trie, stop when the limit breaks, and count the nodes. Each distinct subarray is stored once.

## Key insight

Equal subarrays follow the same path from the root, so a subarray is new exactly when its last number needs a new node. The divisible count never goes down as a subarray grows, so once it passes k that start is finished.

## Questions that lead there

1. Show `question`. Which subarrays hold at most one number divisible by 2? Which of those hold the same values?
2. How would you count each one once, with no cleverness? Show `collect`, then step through it.
3. Look at the first row of cells. To check `[4, 3, 4]` after `[4, 3]`, how many numbers were copied and counted? How many of them were new?
4. So for one start, how could you move to the next subarray for the price of one number?
5. As the end moves right, can the number of divisible elements go down? What does that let you do once it passes k?
6. Two starts read the same numbers. How could you store both so that the shared part is there once?
7. Show `walk` and step through start 0. What does the path from the root to a node spell? Why is the rest of the row crossed out?
8. Step on to start 2. It reads 4, and the node is already there. What does that tell you about this subarray?
9. What does one new node mean? So what is the answer when every start is walked?

## Traps

- **Stopping when the count reaches k.** Ask whether a subarray with exactly k divisible elements is allowed. Let them run `exactly-k`.
- **Counting every place.** Ask how many different subarrays four equal numbers give. Let them run `same-run`.
- **Skipping the number that breaks the limit, then reading on.** Ask what the path spells after the skip, and whether those numbers are neighbours. Let them run `example-4`.
- **Not going back to the root for each start.** Ask what the path spells if the next start carries on from the last node. Let them run `example-1`.
- **Not setting the divisible count back to zero for each start.** Ask what start 1 has read before its first number. Let them run `example-2`.

## Prerequisites

- Arrays, and what a subarray is.
- The remainder, and using it to test whether one number divides another.
- A set, and why it keeps equal items once.
- A tree of hash maps, where each node leads to its children by value.
