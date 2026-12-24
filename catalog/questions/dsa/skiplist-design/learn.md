## Pattern

A skip list: sorted linked lists over one another, where the higher ones hold fewer values and let a walk jump.

## Key insight

A link that lands below the target jumps only over values too small to be the target. So search the sparsest list first, and drop down when its next value is not below the target. A coin decides how many lists each new value joins, so nothing is ever rebuilt.

## Questions that lead there

1. Show `question`. What does each call have to answer?
2. Keep the values in one sorted linked list. How does a search find 20? Show `one-list`, then step through it.
3. How many values can one search pass when 20,000 are stored?
4. Suppose the head also had a link straight to 9. When is it safe for a search to take it?
5. Which values does that jump skip, and why can none of them be the target?
6. Which list should a search start on, and what does it do when the next value is not below the target? Show `walk`, then step through it.
7. Who should be on the higher lists? What would keeping perfect gaps cost after every add?
8. Could a new value decide its own height, without looking at the others? If half the values go up from each list, how many lists are there?
9. What must `add` remember from its walk to link the new node in? Show `every-call`, then step through the adds.
10. What does `erase` have to undo, and on which lists? Step to the erase.

## Traps

- **Keeping values in a set.** Ask: "Add the same number twice and erase it once. Is it still there?" Let them run `duplicate-trap`.
- **Erase that returns true for nothing.** The walk always stops somewhere. Ask what the next node holds when the number was never added. `empty-searches` shows the case with no next node at all.
- **Unlinking from the bottom list only.** The erased node can still be reached from a higher list. Ask which nodes still lead to it. Step the last picture to the erase.
- **Sizing for small values.** Ask what the largest value is. Let them run `value-limits`.

## Prerequisites

- Linked lists: adding and removing a node in place.
- Binary search, as an example of halving what is left.
- A fair coin: half of the flips are heads, on average.
