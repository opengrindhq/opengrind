## Pattern

Union-find to count connected pieces. The answer comes from the count, with one check that there are enough cables.

## Key insight

A cable whose two ends are already in one piece is spare, so it can move without splitting anything. Each move joins two pieces at most, so the answer is the number of pieces minus one. There are enough spare cables exactly when there are at least n - 1 cables in all.

## Questions that lead there

1. Show `question`. Which cables could you unplug without cutting anyone off?
2. Show `spare` up to the spare cables. Unplug both orange cables. Are computers 0 to 3 still linked? Could you have picked another two? Then show the moves.
3. How many pieces can one move join together? So how many moves do three pieces need?
4. Before any cable is read, how many pieces are there?
5. A cable arrives. When does the count of pieces drop, and when does it stay the same?
6. How can you tell whether two computers are already in one piece? Show `merge`, then step through it.
7. How many cables does it take to get from n pieces down to one? What if you have fewer?
8. Show `too-few`, then step through it. Which move has no cable to use?
9. With n - 1 cables or more, can the spares ever run out before the moves are done?

## Traps

- **Counting every cable as a join.** Ask: "Does a cable that closes a loop lower the count of pieces?" Let them run `two-triangles`.
- **Forgetting the cable count.** Ask: "Which cable would the last move use?" Let them run `not-enough-cables`.
- **Returning the number of pieces.** Ask how many moves a network in one piece needs. Let them run `already-linked`.
- **Recursing down a long line.** If they search the graph instead, ask how deep the search goes on a line of 50,000 computers. Let them run `large-two-halves`.

## Prerequisites

- Graphs as lists of links, and what a connected piece is.
- Arrays, and following a pointer from one position to another.
