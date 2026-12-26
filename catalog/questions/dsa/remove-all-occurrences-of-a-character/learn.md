## Pattern

Filtering: one pass over a string that keeps the characters passing a test, in order.

## Key insight

Each character can be decided on its own, by comparing it with `x`. So one pass is enough, and every copy of `x` gets the same answer.

## Questions that lead there

1. Show `question`. What should come back? How many characters have to go?
2. How would you do it with no cleverness at all, one copy at a time?
3. After one copy is cut out, which characters have to move? What if a million characters are all `x`?
4. To decide about one character, what do you need to know about the characters around it?
5. So what one question can you ask at each position, and what happens for each answer? Show `one-pass`, then step through it.
6. Look at the crosses. Why can no copy slip past?
7. Why are the characters in `kept` still in the right order?
8. What if the loop stopped asking after one copy? Show `first-only`, then step through it, and stop when the first red box appears.
9. What comes back when `s` is empty, or when every character is `x`?

## Traps

- **Removing only the first copy.** Ask: "What happens to the second copy?" Let them run `repeated-char`.
- **Losing the last character.** Ask: "Which character does your loop look at last?" Let them run `no-occurrence`.
- **Ignoring case.** Ask: "Is a capital A the same character as a small a?" Let them run `case-sensitive`.

## Prerequisites

- Looping over the characters of a string.
- Adding a character to the end of a list or a string.
