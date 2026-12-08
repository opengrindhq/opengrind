## Pattern

Finding one string inside another, where a match can start at many positions and those matches can overlap.

## Key insight

When the pattern matches from one start, that match already tells you what the letters of later starts must be. Store how far each position of the text agrees with the start of the pattern, and the matches can be counted without comparing any letter twice.

## Questions that lead there

1. For one start position, how many letters do you compare before you know it is a match or a miss?
2. In text cacaca with pattern ca, what did the check at position 0 already tell you about position 1?
3. If a check at one start matches several letters, what do you know about the check one step later?
4. Is there a way to reuse what an earlier check revealed, instead of starting over at each position?
5. If you could store one number per position of the text, what would that number measure?
6. Once you have those numbers, how do you count the full matches without looking at any letter again?

## Traps

- **Jumping past a match.** The candidate counts a match and then skips ahead by the pattern length. Ask: after a match, can the next one start inside it? Let them run `run-overlap`.
- **Counting partial agreement.** The candidate counts any position where the first letter agrees. Ask: does matching the first letter make it a match? Let them run `near-miss-end`.
- **Missing overlapping starts.** The candidate assumes matches cannot share letters. Ask: in text abababab with pattern aba, where can the starts be? Let them run `alt-overlap`.
- **Off-by-one at the last window.** The candidate stops one start early, or reads past the end. Ask: what is the last start that still leaves room for the whole pattern? Let them run `whole-word`.

## Prerequisites

- Indexing strings and finding the last valid start position.
- Comparing two strings letter by letter.
- Reasoning about ranges that overlap.
