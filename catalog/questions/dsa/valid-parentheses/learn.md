## Pattern

Match each closing bracket with the most recent opening bracket that is still waiting, one pass from left to right.

## Key insight

Only the newest open bracket can be closed next. So the open brackets form a pile where you only ever touch the top. If the top does not match the closer, no later bracket can fix it, so the answer is false.

## Questions that lead there

1. Which open bracket does a closing bracket have to match?
2. Does counting each kind of bracket tell you enough? Try an interleaved string by hand.
3. What structure lets you see the newest open bracket and remove it quickly?
4. At the end of the string, what does a non-empty pile mean?
5. Could a closing bracket ever arrive when nothing is open? What should you return then?

## Traps

- **Only counting.** Ask: "Does the order of the brackets matter here?" Let them run `interleaved`.
- **One kind of bracket.** Ask: "Should a square bracket close a round one?" Let them run `mixed-kinds`.
- **Ignoring leftovers.** Ask: "What is left over when the string ends with brackets still open?" Let them run `all-open`.

## Prerequisites

- Strings and one pass over their characters.
- A last-in, first-out pile and its push and pop operations.
