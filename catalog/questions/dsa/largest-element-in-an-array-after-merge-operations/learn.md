## Pattern

Greedy, in one walk from the end to the front: let each element join the group on its right whenever it can.

## Key insight

Whatever is left at the end is a group of neighbours merged into its last element. An element that joins a group never needs its own try as a last element, because its group would be only a part of the bigger one.

## Questions that lead there

1. Show `question`. Which moves are allowed, and why is there no arrow from the 9 to the 1?
2. Try `[2, 2, 3]`. Does it matter which two you merge first?
3. Take any value left at the end. Which elements went into it, and where did they sit in the array?
4. Suppose you know the last element of that group. In what order should the elements before it join?
5. An element is bigger than the total so far. Could any other order let it in?
6. Show `every-group`, then step through it. How many groups did we build, and which ones were only parts of another?
7. How many additions is that when 100,000 values rise?
8. Once an element has joined a group, do we need to try it as the last one?
9. So where should the walk start, and what happens when an element can't join? Show `one-scan`, then step through it.
10. What is left to compare when the walk reaches the front?

## Traps

- **Comparing with the neighbour instead of the group's total.** Ask: "After some merges, what would this element really move into?" Let them run `neighbour-trap`.
- **Refusing an equal element.** Ask what "at most" says about a tie. Let them run `tie-chain`.
- **Leaving out the group at the front.** Ask which total was never compared. Let them run `example-1`.
- **A total in a 32-bit integer.** Ask how large one group can get. Let them run `full-row`.

## Prerequisites

- Arrays and a single loop that goes backwards.
- Keeping a total and a best-so-far while looping.
