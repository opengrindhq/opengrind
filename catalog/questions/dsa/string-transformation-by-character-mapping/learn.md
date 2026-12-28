## Pattern

A lookup table from each letter to its one target, then a count of the letters left free.

## Key insight

Equal letters can never be split, so each letter needs one target. Letters that wait for each other in a loop need one letter to park on, and any letter the target never uses will do.

## Questions that lead there

1. Show `question`. After a move, can two equal letters ever become different again?
2. So what must be true each time a letter of the source comes back? Show `clash`, then step through it.
3. May two different letters end up as the same letter? Try it on the second example.
4. Say every letter has one target. Would you now just make the moves? Show `fused`, then step through it. Where did it go wrong?
5. In the second example, which move has to come first, and why?
6. Draw an arrow from each letter of the first example to the letter it must become. What shape do you get? Show `parked` at its first stage.
7. Which letter could hold c for a moment without getting in the way? Step through the rest of `parked`.
8. Do we have to make the moves to answer the question? What is enough to know? Show `check`, then step through it.
9. When is no letter free, and what can you still do then? Show `none-free`.
10. What if the free letter is in the source? If its moves lead into a loop, which loop letter needs the same target as the letter just before the loop?

## Traps

- **Stopping after the table.** Ask where the first letter would go when every letter is taken. Let them run `full-alphabet-cycle`.
- **Saying no to every loop.** Ask whether two letters can trade places with a third one's help. Let them run `swap-pair`.
- **Refusing two letters that share a target.** Ask whether merging is allowed. Let them run `merge-all`.
- **Counting the source's letters.** Ask which string decides whether a letter is free at the end. Let them run `halved-alphabet`.
- **Counting before comparing the strings.** Ask how many moves equal strings need. Let them run `full-alphabet-same`.
- **Skipping the length check.** Ask what reading in pairs does with the extra letter. Let them run `longer-target`.

## Prerequisites

- Strings, indexed by position.
- Lookup tables (hash maps) and sets.
