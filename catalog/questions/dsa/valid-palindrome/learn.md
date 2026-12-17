## Pattern

Two pointers from opposite ends. Each step crosses out one character that doesn't count, or settles one pair.

## Key insight

Each character that counts has exactly one partner, equally deep from the other end. Skip what doesn't count, one end at a time, and the partners meet inside the original string. So the cleaned copy never has to be built.

## Questions that lead there

1. Show `question`. Which of these characters count, and what does the cleaned text say?
2. How would you check it in the most direct way? Show `clean-copy`, then step through it. What happens to a dash, and to a capital?
3. How much extra memory do the copy and its reverse take for 200,000 characters?
4. When you compare the copy with its reverse, which character does the first one meet? And the second? Show `partners` up to the crossed-out characters, then the pairs.
5. If you start at both ends of the original string and one end is on a symbol, which end should move? What should the other one do?
6. Show `close-in`, then step through it. At each step, why is the crossed-out or green character finished? Then show `even`: what happens when there is no middle character?
7. When both ends are on characters that count, how do you know they are partners?
8. Show `mismatch`, then step through it. What would happen to the `s` if it didn't wait? And why can the walk stop at the first pair that differs?
9. What should happen on a string with only punctuation? Show `nothing-counts`, then step through it.

## Traps

- **Keeping punctuation.** Ask: "Does a comma change whether a phrase reads the same both ways?" Let them run `commas-and-caps`.
- **Dropping digits.** Ask: "What does your cleanup do with a digit?" Let them run `digit-not-letter`.
- **Comparing without ignoring case.** Ask: "Are a capital and its small letter the same here?" Let them run `capital-trap`.
- **Moving both ends after a skip.** Ask: "The other end was on a letter. Has it met its partner yet?" Let them run `waiting-letter-trap`.

## Prerequisites

- Reading a character of a string by its position.
- Telling letters and digits from other characters, and changing a letter to lower case.
