## Pattern

A window that slides along the string. It grows on the right, and its left edge moves forward only when a repeat forces it.

## Key insight

A run with no repeats can grow to the right without rechecking the characters it already holds. A repeat only pushes the left edge past the old copy, and never back. So each character is passed once by each edge, and every step does constant work.

## Questions that lead there

1. Check one piece end to end (`piece`). How many pieces does a long string have, and how many characters does each check read?
2. Show the walk from each start on the first example (`question`, then `walks`). What does the walk from the second start read again?
3. When a repeat appears, which characters in the run are still safe to keep? Show the window (`window`) and point at the bracket.
4. Where was the repeated character last seen? Does that spot lie inside the window, or behind its left edge?
5. If the old copy lies behind the left edge, does the window need to change at all?
6. Walk `abba` by hand with the left edge moving back. Where does the left edge go, and is that place still in the run?
7. How many times can each edge move across the whole string? What does that say about the total work?

## Traps

- **Moving the left edge back.** Ask: "Can the left edge ever get further left?" Let them run `repeat-behind-trap`.
- **Stopping one character short.** Ask: "Which character does your loop look at last?" Let them run `tail-window-trap`.
- **Restarting at the repeat.** Ask: "Which characters before the repeat are still free of repeats?" Let them run `restart-trap`.
- **Counting distinct characters.** Ask: "Does the run have to be made of neighbours?" Let them run `distinct-count-trap`.

## Prerequisites

- Strings as sequences of characters, and indexing into them.
- Using a map or set for quick lookup.
