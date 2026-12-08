## Pattern

One pass over a linked list, remembering which values you have already kept.

## Key insight

A node is a repeat exactly when its value was already kept earlier in the list. Because the list is unsorted, equal values can sit far apart, so you must remember every kept value, not just the one before.

## Questions that lead there

1. If the list were sorted, where would equal values sit? Is that true here?
2. Take a node in the middle. What must you know about the nodes before it to decide whether to keep it?
3. Could you decide that by looking only at the node right before it? Try a copy that is far away.
4. What is a cheap way to remember many values and check one quickly?
5. When you find a repeat, what has to change in the list to remove it?

## Traps

- **Checking only neighbours.** Ask what happens when the copy is two nodes away. Let them run `spaced-repeat`.
- **Removing every copy.** Ask whether the first copy should survive. Let them run `pair-same`.
- **Repeats all the way through.** When every node is equal, only the first one may stay. Let them run `all-same`.

## Prerequisites

- Walking a linked list and changing its links.
- Using a set to check whether a value was seen before.
