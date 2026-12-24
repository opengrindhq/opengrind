## Pattern

A stack: read the parts of the path in order, put each name on top, and let each double dot take the top name off.

## Key insight

The stack holds the names from the root to where we are. Going up leaves the deepest directory, which is the last one we went into and haven't left. So the name a double dot cancels is always on top.

## Questions that lead there

1. Show `question`. If you cut this path at its slashes, what kinds of parts do you get?
2. Which of those parts change where you are, and which change nothing?
3. You keep a list of the names on the way down. What does a name do to it, and what does a double dot do?
4. Suppose each change builds a new list. Show `new-lists`, then step through it. How much of each new list was already in the one before?
5. Which end of the list ever changes? What do you call a list that only changes at one end?
6. In `question`, which name does the second double dot cancel? Is it the last name in the path before it?
7. Show `cancel`, then step through it. Why is the right name always on top?
8. What does an empty stack say about where you are? What should a double dot do then? Show `at-the-root`.
9. Are three dots a move up or a name? Show `starts-with-dots`, then step through it.
10. How do you turn the stack back into a path? What if no name is left?

## Traps

- **Going above the root.** Ask: "Where are you when the stack is empty, and what is above that?" Let them run `root-climb`.
- **Taking any two dots for a move up.** Ask what the code does with `..x`. Let them run `triple-dot`, then `dots-inside-names`.
- **Repeated slashes.** Ask what part stands between two slashes in a row. Let them run `double-slash`.
- **Nothing left at the end.** Ask what the path to the root itself looks like. Let them run `root-climb-many`.

## Prerequisites

- Splitting a string on a character, and joining a list of strings.
- A list you add to and take from at one end.
