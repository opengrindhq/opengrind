## Pattern

Two stacks that meet at the cursor. One holds the letters before it and the other the letters after it, each with the nearest letter on top.

## Key insight

Every call works right next to the cursor. Keep the text on each side apart, and no edit has to copy or shift the letters further away. A move of one step carries one letter across.

## Questions that lead there

1. Show `question`. After `cursor_left(9)` and `cursor_right(3)`, which letters are before the cursor and which are after it?
2. What is the simplest way to store the text and the cursor? What does a cursor move change?
3. What must happen to the string when you add letters in its middle? Show `one-string`, then step to `add_text("ab")`.
4. Which letters did that call copy, and did any of them change?
5. How many letters could one edit copy after 20,000 calls that each add 40?
6. Which letters does any call really need?
7. If the two sides are kept apart, which end of each side should be the cheap one? Show `crossing`, then step through it.
8. Why does the last letter to cross come back first, and why is that the right order?
9. Now run the test from the start. Show `two-stacks`, then step through it. What happens to the right side when `ab` is added?
10. How much work is a cursor move now? How does it know when to stop?
11. What should a move return when more than ten letters are before the cursor? Show `whole-side`.

## Traps

- **Returning the whole left side.** Ask: "How many letters may the answer have?" Let them run `cap-ten-mid`, then step through the picture of returning the whole left side.
- **Moving past the front or the end.** Ask: "What does the loop take when that side is already empty?" Let them run `empty-start-moves`.
- **Returning k from a delete.** Ask: "How many letters were there to remove?" Let them run `delete-past-start`.
- **Taking letters back from the wrong end of the right side.** Ask: "Two letters crossed. Which one is next to the cursor now?" Let them run `example-1`.
- **Giving the last letters backwards.** Ask: "In which order does the left list hold its letters?" Let them run `cap-ten-mid`.

## Prerequisites

- Stacks: push, pop, and what the top means.
- What it costs to add or remove at the end of a list, and in the middle of one.
- Taking a slice from the end of a list or a string.
