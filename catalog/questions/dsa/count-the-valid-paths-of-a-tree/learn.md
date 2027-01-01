## Pattern

Cut a tree at its special nodes, count the pieces that are left, then join them back through each special node.

## Key insight

A valid path has exactly one prime, so count it at that prime. Its ends are the prime itself and a node in a piece touching it, or nodes in two different pieces touching it.

## Questions that lead there

1. Show `question`. Is the path from 1 to 6 valid? Is the path from 1 to 4? Why not?
2. How would you find every valid path with no cleverness at all? Show `every-walk`, then step through it.
3. Why are earlier starts crossed out?
4. How many node visits is that for 100,000 nodes?
5. Nodes 1 and 4 are neighbours and neither is prime. Does a path from 1 to a node elsewhere meet different primes from a path from 4?
6. So which nodes can be counted together? Show `cut-pieces`, then step through it.
7. Put the prime 2 back. Which paths have 2 as their only prime?
8. A new piece joins at a prime. Who can each of its nodes pair with? Show `join-pieces`, then step through it.
9. What does the edge between 3 and 7 add, and why?
10. Could the same path be counted at two different primes?

## Traps

- **Forgetting that the prime can be an end.** Ask: "Is the path from 1 to 2 valid?" Let them run `example-1`.
- **Treating 1 as prime.** Ask what divides 1. Let them run `star-three`.
- **Walking through a prime while finding a piece.** Ask what a piece must never hold. Let them run `deep-path-five`.
- **Counting pairs inside one piece.** Ask how many primes are on the path between two nodes of the same piece. Let them run `skewed-star-six`.
- **A sieve that stops one step early.** Ask whether the last label itself is ever crossed off. Let them run `typical-four`.

## Prerequisites

- Storing a tree as a list of neighbours for each node, and walking it.
- Finding all primes up to a limit with a sieve.
- Counting pairs between two groups by multiplying their sizes.
