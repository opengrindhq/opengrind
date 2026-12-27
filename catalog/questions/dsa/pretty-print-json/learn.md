## Pattern

One pass over a string, carrying a running count of open brackets and a short piece of text that isn't finished yet.

## Key insight

A line's indent is the number of brackets still open around it, so one number carries it along. A closing bracket lowers that number, then waits, because a comma may still join its line.

## Questions that lead there

1. Show `question`. Look at the line with `b`. Why does it start four spaces in?
2. How could you work out that indent using only the text before `b`?
3. Move along by one character. Which characters change the count, and by how much?
4. So what one number do you carry along?
5. You have read `a`. Can you print a line yet? What are you waiting for?
6. Which characters tell you that a line has ended? Show `walk`, and step until `a:[` is printed.
7. Next comes `]`. Is there anything to print before it? What happens to the depth?
8. Before the next step: `}` arrives while `]` is waiting. At which depth is `]` printed? Step on and check.
9. Why didn't we print `}` straight away? Show `too-early`, then step through it.
10. The text is over and one bracket is still waiting. What is left to do? Go back to the last step of `walk`.

## Traps

- **Printing a closing bracket at once.** Its comma ends up on a line of its own. Ask what may come right after the bracket. Let them run `comma-after-close`.
- **Counting only curly braces.** A list's items then get no line or indent of their own. Ask where the 1 in `{a:[1,2]}` should sit. Let them run `bracket-trap`.
- **Lowering the depth before printing what waits.** The last item inside the brackets lands one level too shallow. Let them run `single-field`.
- **Printing an empty line.** In `{}` nothing waits when `}` is read. Ask what gets printed then. Let them run `example-3`.
- **Forgetting the last line.** No character comes after the final bracket to end its line. Let them run `min-size`.

## Prerequisites

- Reading a string one character at a time.
- Building a string piece by piece, and repeating a string.
