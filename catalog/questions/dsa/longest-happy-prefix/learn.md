## Pattern

Reuse what a shorter check already found. Each new position builds on the matches found for the positions before it.

## Key insight

The longest happy prefix of a longer text is either the previous match extended by the new letter, or a shorter match that the previous steps already found. So one pass, with a fallback step, covers every length.

## Questions that lead there

1. Which length would you try first? Which one next?
2. For one length, how many letters do you compare? Do the lengths share any work?
3. Suppose the text so far ends in a match of length k. What happens when the next letter is different?
4. Is the shorter match you fall back to already known from earlier steps?
5. So how many times can the match length grow, and how often can it shrink?
6. What does that say about the total work for the whole string?

## Traps

- **Looking for a repeat in the middle.** Ask whether the match has to reach the end of the string. Let them run `inner-repeat-trap`.
- **Comparing only the outer letters.** Ask whether a longer match needs the first and last letters to agree. Let them run `first-letter-trap`.
- **Restarting from zero after a miss.** Ask whether a shorter match could still be alive. Let them run `fallback-trap`.

## Prerequisites

- Comparing strings letter by letter, with indexes.
- Knowing that a loop with a fallback step can still run in linear time when each step moves the state one way.
