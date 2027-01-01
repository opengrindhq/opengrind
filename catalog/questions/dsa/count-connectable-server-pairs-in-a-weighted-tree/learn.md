## Pattern

A depth-first search from every node of a tree, with one count for each edge that leaves the node.

## Key insight

Two routes from a center share a cable exactly when they start on the same one. So the number of servers in range behind each cable is enough to count the pairs.

## Questions that lead there

1. Show `question`. Take server 0 as the center. Which other servers are at a multiple of the signal speed?
2. Which two of those can't be linked by server 0, and why?
3. How would you count the pairs for every server with no cleverness? Show `every-pair`, then step through it.
4. How much work is that for 1,000 servers?
5. Suppose two routes start on different cables. Can they meet later? What if they start on the same cable?
6. So what do you need to know about the servers behind one cable? Show `one-center` with the servers behind each cable.
7. Show the square. Which cells can't be pairs that link? Step to the crossed cells.
8. How many cells are left, and why must you halve them?
9. How do you find the count behind one cable? Show `walk`, then step through it.
10. In `walk`, server 1 is out of range of server 0. Should the walk stop there?

## Traps

- **Stopping at a server that is out of range.** Ask: "What is the distance to the server just past it?" Let them run `pruned-trap`.
- **Counting pairs behind the same cable.** Ask which cable both routes start on. Let them run `example-2`: server 0 has three servers in range and links none.
- **Counting each pair twice.** Forgetting to halve doubles every count. `example-2` shows 6 where the answer is 3.
- **Counting cables and not their lengths.** Ask what the distance is made of. Let them run `example-2`, where every cable is longer than 1.
- **Counting the center.** Its distance to itself is 0, a multiple of everything. `two-servers` must give no pairs.

## Prerequisites

- Storing a tree as a list of neighbours for each node.
- Depth-first search that remembers which node it came from.
- Remainders, to test for a multiple.
