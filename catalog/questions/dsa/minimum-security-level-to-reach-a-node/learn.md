## Pattern

Binary search on the answer, with a breadth-first search to check each guess.

## Key insight

Raising the clearance opens edges and never shuts one. So if a clearance fails, every lower one fails, and if it works, every higher one works.

## Questions that lead there

1. Show `question`. The route through nodes 1 and 2 has levels 2, 3 and 5. What clearance does it need, and why isn't it 5?
2. Suppose someone hands you a clearance. How would you check whether it gets you from `u` to `v`?
3. How would you find the smallest one with no cleverness at all? Show `every-clearance`, then step through it.
4. Look at the row of nodes reached. Does it ever go down as the clearance rises? Why not?
5. How many tries could that take when levels go up to a billion?
6. Say clearance 4 fails. What do you now know about 0, 1, 2 and 3?
7. Say clearance 7 works. What do you know about 8 and 9? Can we throw 7 away too?
8. Which clearance is sure to open every edge? What does it mean if that one fails?
9. So which clearance would you try first, and what next? Show `halve-clearances`, then step through it.

## Traps

- **Counting an edge whose level equals the clearance as open.** Ask: "Is 5 less than 5?" Let them run `single-edge`, where this returns 5 and the answer is 6.
- **Walking edges both ways.** Ask which way the arrow points. Let them run `one-way-trap`, where this returns 6 and the answer is -1.
- **Taking the route with the fewest edges.** Ask whether a longer route could have lower levels. Let them run `dead-end-branch`, where this returns 10 and the answer is 7.
- **Leaving out the check that an answer exists.** Ask what the search returns when nothing leads to the target. Let them run `disconnected`, where this returns a clearance and the answer is -1.
- **Moving high to one below the middle when the middle works.** Ask whether the middle itself could be the answer. Let them run `example-1`, where this returns 7 and the answer is 8.

## Prerequisites

- Breadth-first search over a directed graph.
- Binary search for the first place where a no turns into a yes.
