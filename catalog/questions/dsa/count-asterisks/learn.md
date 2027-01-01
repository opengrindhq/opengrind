## Pattern

One pass over a string with a flag that says whether we are inside a pair.

## Key insight

Each bar either opens a pair or closes the open one, and the two take turns. So one true-or-false value, flipped at every bar, says whether an asterisk is inside. No bars have to be counted again.

## Questions that lead there

1. Show `question`. Which asterisks count here, and which don't?
2. The third asterisk has a bar on each side. Why does it still count?
3. Cover everything after one asterisk. Can you still tell if it is inside a pair? What would you count?
4. What does an odd number of bars before it mean? And an even number? Show `bars-before`, then step through it.
5. How often does that code count the first bar?
6. Did we need the number of bars, or only one fact about it?
7. What does each new bar do to that fact?
8. What should the flag be before the first bar? Show `flip`, then step through it.
9. What does the code do at a letter?

## Traps

- **Handling only the first pair.** Ask: "What happens at the third bar?" Let them run `second-pair-trap`.
- **Leaving out any asterisk with a bar on each side.** Ask: "Do those two bars belong to the same pair?" Let them run `outside-both-ends`.
- **Never turning the flag off.** Ask: "Where does a pair end?" Let them run `star-bar-cycle`.
- **Starting the flag as true.** Ask: "Is any pair open before the first character?" Let them run `single-star`.

## Prerequisites

- Looping over the characters of a string.
- Keeping a true-or-false value from one step of a loop to the next.
