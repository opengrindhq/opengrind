## Search forward over counter values

Doubling climbs fast, but only a few doublings are allowed. Going up from 1, it's hard to tell which numbers deserve one.

The simplest way is to try every order of moves, shortest first. Find all the places one move can reach, then all the places two moves can reach, and so on. This is called breadth-first search.

A place is more than the number on the counter. Reaching 4 with a doubling left is better than reaching 4 with none. So each place is a number together with the doublings used so far.

The picture below runs it for a target of 7 with one doubling. The upper row has used no doubling, the lower row has used one. Watch how many cells fill before 7 is taken.

<figure data-figure="spread"></figure>

It is correct, because a cell is only taken after every cell with fewer moves. But eleven cells were taken for a four-move answer, and the target can be a billion. There is up to one cell for every number and every count of doublings. That is O(target × max_doubles) time, and the same space.

## Undo moves from the target

Adding is never in short supply, but doublings are. So ask what one doubling is worth. The picture below spends the same doubling at three different moments.

<figure data-figure="late-double"></figure>

Doubling 3 replaces three adds with one move. Doubling 1 replaces one add with one move, which saves nothing. The larger the number we double, the more we save, so doublings belong as close to the target as possible.

That makes the target the easy end to start from. Ask what the counter showed just before it:

- **The number is odd.** Doubling never gives an odd number. So the last move was an add, and we subtract 1.
- **The number is even, and a doubling is left.** Undo a doubling now and halve the number.
- **No doubling is left.** Only adds remain, so climbing from 1 takes the number minus 1.

The picture below runs this for the same target of 7. Watch the orange numbers: no move is ever spent on them.

<figure data-figure="walk-back"></figure>

### Why halving at once is safe

Suppose we subtract from an even number first, and halve later. We must subtract twice to reach an even number again. Those two subtractions before the halving do the work of one after it. So waiting costs an extra move for every two subtractions.

If we never halved again, we would subtract all the way down. That is never shorter than halving once and then subtracting. Either way, halving now is at least as good. Making the best choice at each step and never going back is called a greedy algorithm.

### The traps

**Count the doublings.** The picture below halves every even number, for a target of 8 with one doubling allowed.

<figure data-figure="blind"></figure>

**Finish at 1, not 0.** The counter already shows 1, so the last stretch takes the remaining number minus 1. For a target of 12 with no doublings, the answer is 11.

### Cost

An odd number loses 1, and the next step halves it. So the number halves at least once every two steps, which is O(log target) time. A billion takes fewer than 60 steps. The adds at the end are one subtraction in the code, however many there are. Only a few numbers are kept, so space is O(1).
