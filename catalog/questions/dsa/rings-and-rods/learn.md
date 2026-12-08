## Pattern

Group items by a key, then check each group once.

## Key insight

Each rod is a small bucket. A rod only needs a record of which colors have reached it, so a repeat of a color changes nothing and the record never grows.

## Questions that lead there

1. How many rods are there, and what does a rod number tell you?
2. What is the smallest thing you could store for one rod that answers "does it have all three colors?"
3. If the same color lands on a rod twice, does the record change?
4. After reading the whole string, how do you find the rods that are full?

## Traps

- **Counting rings, not colors.** Ask: "Can a rod hold three rings and still miss a color?" Let them run `three-rings-not-three-colors`.
- **Dropping the last ring.** Ask: "Does your loop read the final pair of characters?" Let them run `last-ring-completes`.

## Prerequisites

- Reading a string two characters at a time.
- Yes-or-no flags, stored as a number or a set.
