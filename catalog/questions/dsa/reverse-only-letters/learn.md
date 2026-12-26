## Pattern

Two pointers from opposite ends, where each one steps past what must stay put and stops only on what must move.

## Key insight

The first and last letters want each other's places. Swap them and both are finished, so what lies between is the same task, smaller.

## Questions that lead there

1. Show `question`. Which characters moved, and which stayed exactly where they were?
2. If you wrote the letters down on their own, in which order would you put them back?
3. How do they get back without moving anything else? Show `refill`, then step through it.
4. How much extra memory does that list need when every character is a letter?
5. Look at only the first letter and the last letter. Where does each one belong?
6. So what can you do with those two, without any list? Are they finished after that?
7. What should each end do when it is on a symbol? Must the other end move too?
8. What is left to do after a swap, and when do you stop? Show `swap-ends`, then step through it.
9. What if the two ends meet on a letter? What if there are no letters at all?
10. What goes wrong if the code only knows lower-case letters? Show `missed-capital`, then step through it.

## Traps

- **Reversing everything.** Ask: "Where does the dash go after a full reversal?" Let them run `reverse-whole-trap`.
- **Missing the capitals.** Ask: "Is a capital B a letter here?" Let them run `upper-case-trap`.
- **Moving both ends after a skip.** Ask: "Only the left end is on a symbol. Should the right end move?" Let them run `symbol-at-one-end`.
- **One range for all letters.** Ask: "Which characters sit between capital Z and small a?" Let them run `long-mixed-word`: the underscore moves.
- **Skipping in an inner loop with no check that the ends have met.** Ask what stops the skipping when there is no letter. Let them run `all-same-symbol`: the left end runs off the string.

## Prerequisites

- A string as a list of characters, and swapping two positions in a list.
- A loop with two positions that move toward each other.
