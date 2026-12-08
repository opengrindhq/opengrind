## Pattern

Track where each balanced piece starts and ends as you walk the string once, and measure each piece as it closes.

## Key insight

Keep the positions of unmatched opening brackets. When a closing bracket matches one, the gap to the position below it is the length of a balanced piece. A closing bracket with nothing open before it starts over.

## Questions that lead there

1. Which brackets in a string can be matched with each other?
2. When a closing bracket arrives, which opening bracket does it match?
3. If you know that opening bracket's position, how long is the piece it closes?
4. What should happen to the record when a closing bracket has nothing open to match?
5. How would you handle a run of opening brackets that never close?
6. What single value can stand in for the start of the string, so every piece has a starting point?

## Traps

- **Counting matched pairs anywhere.** Ask: "Must the pairs touch each other?" Let them run `reset-after-extra-close`.
- **One pass from the left.** Ask: "What happens to a run of open brackets that never close?" Let them run `dangling-open-trap`.
- **No base for the stack.** Ask: "What is the length of the piece `()` when nothing is left on the stack?" Let them run `single-pair`.
- **Empty input.** Ask what the answer is for no brackets at all. Let them run `empty`.

## Prerequisites

- Lists used as a stack, with push and pop.
- Balanced brackets, and what a matched pair is.
- Measuring a length from two positions.
