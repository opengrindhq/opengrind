## Pattern

Work backwards from the end, taking any step that fits, with a queue of the places that are ready.

## Key insight

The last press is still whole in the target. Take it off, and its spots can be anything, so they help the press before it fit.

## Questions that lead there

1. Show `question`. After all the presses, which one has every letter still showing?
2. Which presses might have no letter left in the target at all?
3. So which press could you find first, just by looking at the target? Show `undo` and take the first two steps.
4. Once that press is taken off, what do we know about the spots under it?
5. Which stamp letters can a question mark match? Step through the rest of `undo`.
6. If two starts fit at the same time, does it matter which one you undo first?
7. How would you find every start that fits, with a plain loop? Show `sweeps`, then step through it. Why isn't one pass enough?
8. How many starts did those passes try, and how many did they undo?
9. When one letter turns into a question mark, which starts could that change? Show `queue`, then step through it.
10. What does it mean if the queue is empty and a letter is left? Show `stuck`.
11. In what order did we find the presses? Show `replay`.

## Traps

- **Returning the presses in the order they were undone.** Ask: "Which press did you find first, and when was it made?" Let them run `overlap-order`.
- **Passing over the row only once.** An undo on the right can free a start on the left. Let them run `prefix-repeats`.
- **Not letting a question mark fit.** Then only whole copies of the stamp are ever found. Let them run `gap-between-stamps`.
- **Returning the presses while a letter is left.** Let them run `last-spot-locked`.
- **Counting a spot twice.** A letter that already fit must not raise the count again when it turns into a question mark. Then a start joins the queue too early. Let them run `large-random-valid`.
- **Undoing a start that is all question marks.** It always fits, so a loop that repeats until nothing changes never ends. Let them run `one-letter-stamp`.

## Prerequisites

- Comparing a short string with a piece of a longer one.
- A queue: first in, first out.
