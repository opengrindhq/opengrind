## Pattern

Fix a starting point, grow the substring one letter at a time, and update a running count instead of starting over.

## Key insight

Two substrings that differ by one letter at the end have counts that differ by one. So the beauty of the longer one comes from a single count change. Only letters that are present belong in the minimum.

## Questions that lead there

1. How many substrings does a string of length n have?
2. If you recount the letters for every substring, how many letter reads is that for n = 500?
3. When the end moves one place right, which counts change?
4. What happens to the minimum if you include letters that never appear?
5. What do you need to restart for each starting position, and what can you keep?

## Traps

- **Counting absent letters.** Ask: "What is the smallest count when a letter never appears?" Let them run `two-letters`.
- **Stopping one letter short.** Ask which substrings end at the last letter. Let them run `end-trap`.

## Prerequisites

- Nested loops over the start and end of a range.
- Keeping a count per letter in an array.
