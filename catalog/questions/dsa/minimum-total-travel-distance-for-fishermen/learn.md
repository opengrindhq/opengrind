## Pattern

Try every order when there are only a few, and make playing out one order cheap with two pointers on a sorted list.

## Key insight

Once the order is fixed, everything else follows, and three gates have only six orders. In the list of free spots, the nearest one is always just beside the stretch the group has already taken.

## Questions that lead there

1. Show `question`. Gate A opens first. Where do its two people go, and how far do they walk?
2. Once you have picked an order, does anyone still have a choice to make?
3. For one order, how would you place everyone with no cleverness at all? What does that cost for 100,000 people and 100,000 spots?
4. Suppose you hold the free spots in a list, in order. Which of them could be the nearest to the open gate? Show `one-order` at its first step.
5. Someone takes one of those two. Which spots could be the nearest now? Step through the rest of gate A's group.
6. Gate B opens. What has to happen to the free list first? Step on to the end.
7. The last person walks 3. Whose spots would you hand out differently?
8. How many orders are there with three gates? Show `every-order`, then step through it.
9. What does playing out one order cost, and what do six cost?

## Traps

- **Opening the gates as listed.** Ask what the second gate finds already taken. Let them run `input-order-trap`: this returns 2, and the answer is 1.
- **Always opening the biggest group first.** It sounds fair, but it can push a small group off its own spot. Let them run `input-order-trap`, which this fails too.
- **Always going from left to right.** Let them run `full-house-small`: this returns 199400, and the answer is 189500.
- **Leaving taken spots in the list.** Then two people share a spot. Let them run `tie-break`: three people at spot 3 all walk 0, and the answer is 2.
- **Using the gate's number as its place in the free list.** That holds only for the first gate. After a cut the places shift, so search the list again. Let them run `gates-on-last-spot`.
- **Breaking ties upward.** The walk is the same length, but the next group finds other spots. Let them run `random-case`.
- **Adding up in 32 bits.** Let them run `far-gate-case`, where the total is almost 5 billion.

## Prerequisites

- Finding a value's place in a sorted list with binary search.
- Listing the orders of three things.
- Cutting a stretch out of an array.
