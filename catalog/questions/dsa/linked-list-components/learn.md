## Pattern

Walk the list once, and use a fast lookup to decide which nodes count. Count groups at the place each one starts.

## Key insight

The neighbours that matter are the ones next to each other in the list, not the ones next to each other in value. A group of wanted nodes is one component, so it only needs counting once. A flag that says whether the previous node was wanted tells you where each group starts.

## Questions that lead there

1. Which values does the question care about, and how quickly can you check membership?
2. Walk the list. Where does a group of wanted nodes begin and end?
3. How many groups does the example have, and which node starts each one?
4. If a wanted node follows an unwanted one, what does that tell you?
5. What should the flag be after an unwanted node?

## Traps

- **Joining values that are close in number.** Ask whether 0 and 1 are next to each other in the list. Let them run `value-neighbours`.
- **Never clearing the flag.** Ask what happens to the flag at an unwanted node. Let them run `two-runs`.

## Prerequisites

- Walking a linked list from the head to the end.
- Hash sets for constant-time membership.
- Keeping a small flag as you walk, instead of looking back.
