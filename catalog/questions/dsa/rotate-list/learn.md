## Pattern

Measure a linked list with one walk, then use its length to find the one place where the links change.

## Key insight

Set the nodes out in a ring, with a gap after the last one. A shift to the right only moves the gap back one node. After as many shifts as there are nodes, it is back where it began. So only `k % n` shifts count, and the gap can move to its final place in one go.

## Questions that lead there

1. Show `question`. What does one shift do to the list?
2. How would you do that with only `next` links? Which node is hard to reach?
3. Show `every-shift`, then step through it. What changes in the ring at each shift, and what stays the same?
4. When does the list look the way it did at the start? How many shifts did that take?
5. So how many of the 7 shifts matter? What must you know about the list to work that out?
6. Show `measure`, then step through it. What else does the counting walk find for you?
7. If the last 2 nodes go to the front, which node becomes the last one? How many links is it from the head?
8. Show `move-the-gap`, then step through it. Which two links change?
9. Why must the new head be saved before the cut?
10. What if the remainder is zero? Show `no-gap`, then step through it. Where does the new head end up?

## Traps

- **Shifting one node at a time for a huge k.** Ask: "How many times would the loop run for two billion?" Let them run `max-nodes-huge-shift`.
- **Forgetting a shift of zero.** Ask which node is the new tail when no nodes move, and what comes after it. Let them run `whole-laps-trap`.
- **Taking the length away only once.** Ask what is left when the shift is two laps or more. Let them run `big-shift-trap`.
- **Dividing before checking for an empty list.** Ask what `k % n` does when there are no nodes. Let them run `empty-list`.

## Prerequisites

- Walking a linked list and reading the next node.
- Setting and clearing links by hand.
- The remainder of a division, `%`.
