## Pattern

Do the expensive work once when the object is built, so that each call is a single random draw.

## Key insight

A linked list can't be indexed, but once its values are copied into an array every node has a position. Then one random position gives every node the same chance, and each call costs one step.

## Questions that lead there

1. What does one call cost if it walks the list? What does 10,000 calls cost?
2. Which work repeats on every call, and which could happen once?
3. Once the values are stored, how many steps does a random pick need?
4. What range of positions should the pick use for a list of three values?
5. Does every position in your range have the same chance, and does each node map to one position?

## Traps

- **Range that runs past the end.** Ask which positions exist in a list of three. Let them run `three-node-long-run`.
- **Leaving out the first node.** Ask whether the head can ever be the answer. Let them run `one-node-many-calls`.
- **Walking the list on every call.** Ask how many steps 10,000 calls take. Let them run `max-random` and count the steps.

## Prerequisites

- Walking a linked list with a pointer and reading its values.
- Picking a random integer in a range, and what an inclusive range means.
