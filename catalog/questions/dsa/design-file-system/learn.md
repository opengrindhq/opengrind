## Pattern

A map from each full path to its value, with a check on the path above it.

## Key insight

The path above a path is the same text with its last name cut off. Keep every full path in a table, so both the check that a path is free and the check that its parent exists are one lookup each.

## Questions that lead there

1. For `/a/b/c`, what is the path above it, and how do you get that from the text?
2. What should a create do when the path already exists? Does the statement want the old value replaced?
3. Why does the root count as existing without anyone creating it?
4. How many calls can there be, and how much work can each call afford?
5. What should a read return for a path that was never created?

## Traps

- **Allowing gaps.** Ask: "Can `/a/b` be made when `/a` does not exist?" Let them run `gap-refused`.
- **Replacing on a second create.** Ask: "What should happen to the value that is already there?" Let them run `second-create-keeps`.
- **Returning zero for a missing path.** Ask: "What does a read return when nothing is at the path?" Let them run `missing-empty`.

## Prerequisites

- Cutting a string at its last separator.
- Keeping a table of values keyed by text.
