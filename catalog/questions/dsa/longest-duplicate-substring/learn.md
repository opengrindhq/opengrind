## Pattern

Finding the longest text that appears more than once, by putting the text that starts at every position into an order.

## Key insight

Two copies of a repeated piece both begin with that piece. If every suffix is sorted, all suffixes that begin with the piece sit in one block, so some neighbouring pair shares the whole piece, and the longest shared front between neighbours is the answer. The copies are allowed to overlap, so nothing needs to be kept apart.

## Questions that lead there

1. Write the simplest method you can think of. How many pieces does it cut out, and how long does each one take to compare?
2. What does a repeated piece look like from the positions where it starts?
3. If you lined up the text from every position, what would make two of those lines useful together?
4. Once the lines are in order, which pairs can share a long front?
5. Can the two copies of a piece overlap? What does that do to a rule that forbids it?

## Traps

- **Comparing only neighbouring positions of the string.** Ask: "Do the two copies have to be next to each other in the string?" Let them run `far-copies`.
- **Forbidding overlap.** Ask whether the statement allows the two copies to share letters. Let them run `overlap-only`.

## Prerequisites

- Strings and substrings.
- Sorting with a custom comparison.
