## Pattern

Pair each removal with the most recent unpaired letter, scanning once from left to right.

## Key insight

A star always cancels the nearest standing letter on its left. The newest standing letter is the one a star meets first, so keeping the letters in a list that you only change at one end is enough.

## Questions that lead there

1. Take `abcd*` by hand. Which letter does the star cancel?
2. Why is that the newest letter and not the first one?
3. When a new letter arrives after a star, where does it go?
4. So where should you keep the standing letters, and which end do you look at when a star comes?
5. After a star cancels a letter, what does the list look like?

## Traps

- **Cancelling the oldest letter.** Ask which standing letter is nearest to the star. Let them run `queue-trap`.
- **Cancelling a letter twice.** Ask what a second star sees after the first has cancelled the letter next to it. Let them run `double-star-trap`.

## Prerequisites

- Strings and a single pass over them.
- Keeping a growing list and changing it at one end.
