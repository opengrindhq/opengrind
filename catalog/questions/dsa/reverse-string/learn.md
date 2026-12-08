## Pattern

A list is changed in place from both ends at once, with each step fixing two positions.

## Key insight

The first and last characters must trade places, and so must the second and second-to-last. Each swap puts two characters where they belong, and the markers move inward until they meet.

## Questions that lead there

1. Where should the first character end up?
2. Can you fix the outside of the list first, then work inward?
3. How many swaps do you need for a list of n characters?
4. When should the markers stop?
5. What happens if the caller needs to see the change, and you only change a local name?

## Traps

- **Assigning a new list to the parameter.** Ask: "Does the caller see that?" Let them run `two-letters`.
- **Running the loop one step too far.** Ask what the middle pair does when the length is even. Let them run `four-letters`.

## Prerequisites

- Lists and indexing.
- Swapping two values, and moving two markers at once.
