## Pattern

A segment tree of counts with lazy flips: a range flip stops at whole stretches, and the nodes below catch up only when someone needs them.

## Key insight

An add of `p` grows the sum of nums2 by `p` times the number of 1s, so only that count matters. Flipping a stretch turns its count into its size minus the old count. So a flip can fix a whole stretch with one subtraction, without visiting the places in it.

## Questions that lead there

1. Show `question`. After all the queries, does anyone ask for a single value of nums2?
2. An add of `p` arrives and three places hold a 1. How much does the sum grow? Does it matter where they are?
3. What is the plainest way to flip a range and keep the count right? Show `walk-the-range`, then step through it. Which queries write many cells?
4. What does that cost for 100,000 flips over 100,000 places?
5. Show `whole-stretch` with only the line before the flip. If you know only the size and the count, can you give the count after the flip? Then show the rest.
6. A flip can start and end anywhere. Which stretches would you keep counts for, so that any range is made of a few of them?
7. Show `flip-the-tree` at the start. What does each node hold? Step to the first flip. How many counts did it write?
8. The nodes under the orange one are now wrong. Who could notice?
9. The next flip needs only part of the orange stretch. What must happen before it goes in? Step on and check.
10. What does an add read, and why is that number always right?
11. What if a node that owes a flip is flipped again as a whole?

## Traps

- **Counting the 1s once, before any query.** Ask: "After this flip, how many 1s are there?" Let them run `stale-count-trap`.
- **Going under a node that still owes a flip.** Its halves are one flip behind, and adding them up overwrites a right count. Ask: "Are these two counts up to date?" Let them run `example-4`.
- **Leaving the mark on after catching up the halves.** The same old flip is then handed down again. Ask: "What does this node still owe?" Let them run `mid-random-a`.
- **Not adding the halves up afterwards.** The nodes above keep an old count. Ask: "Who tells the top node?" Let them run `single-flip-middle`.
- **Stopping one place before r.** Ask: "Is place r part of the flip?" Let them run `one-cell`.
- **A 32-bit sum.** One add can be 10^6 times 10^5. Ask: "How large is that?" Let them run `all-ones-big`.

## Prerequisites

- A binary tree kept in an array, with the children of `node` at `2 * node` and `2 * node + 1`.
- Recursion that splits a range in half.
- Big-O for a tree of halves: about log₂ n levels.
