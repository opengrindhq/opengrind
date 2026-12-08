## Pattern

A window that slides along the string. It grows on the right, and its left edge moves forward only when a repeat forces it.

## Key insight

A run with no repeats can grow to the right without rechecking the characters it already holds. A repeat only pushes the left edge past the old copy, and never back. So each character is passed once by each edge, and every step does constant work.

## Questions that lead there

1. Write the brute force for every start. How many pieces does it test for a long string?
2. When a repeat appears, which characters in the run are still safe to keep?
3. Where was the repeated character last seen? Does that spot lie inside the run, or before its left edge?
4. If the old copy lies before the left edge, does the run need to change at all?
5. How many times can each edge move across the whole string?
6. What does that say about the total work?

## Traps

- **Moving the left edge back.** Ask: "Can the left edge ever get further left?" Let them run `repeat-behind-trap`.
- **Stopping one character short.** Ask: "Which character does your loop look at last?" Let them run `tail-window-trap`.
- **Restarting at the repeat.** Ask: "Which characters before the repeat are still free of repeats?" Let them run `restart-trap`.
- **Counting distinct characters.** Ask: "Does the run have to be made of neighbours?" Let them run `distinct-count-trap`.

## Prerequisites

- Strings as sequences of characters, and indexing into them.
- Using a map or set for quick lookup.
