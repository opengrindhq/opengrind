## Pattern

A hash map from each full path to its value, asked about the path and about its parent.

## Key insight

The parent of a path is the same text cut at its last slash. So "is this path new?" and "does its parent exist?" are each one lookup in the same map.

## Questions that lead there

1. Show `question`. Why does the create of `/us/ny/nyc` fail the first time and work the second?
2. What must the file system remember between calls to answer that?
3. What is the plainest thing to keep? Show `replay`, then step through it.
4. Compare the last two rows of the grid. What changed between those two calls, and what was built twice?
5. With 10,000 creates that all work, about how many old creates are done again?
6. Which calls really change the table? So what could you keep from call to call?
7. Given only the text `/us/ny/nyc`, how do you get its parent? Show `lookups`, then step to the first create that fails.
8. The code never checks `/us` when it creates `/us/ny/nyc`. Why is `/us/ny` enough?
9. The root is never in the table. What does the code do about a path directly under it?
10. What does one call cost now, in terms of the path's length?

## Traps

- **Allowing gaps.** Ask: "Can `/a/b/c` be made when only `/a` exists?" Let them run `gap-refused`.
- **Cutting at the first slash.** Ask: "What is left of `/a/b/c` before its first slash?" Every parent then looks like the root. `gap-refused` catches this too.
- **Forgetting the root.** Ask: "Who created the root, and where would you look it up?" Let them run `one-level`.
- **Replacing on a second create.** Ask: "What should happen to the value that is already there?" Let them run `second-create-keeps`.
- **Storing before checking the parent.** Ask: "What does a create that fails leave behind?" Let them run `failed-create-leaves-nothing`.
- **Returning zero for a missing path.** Ask: "What does a read return when nothing is at the path?" Let them run `missing-empty`.

## Prerequisites

- Looking up a value by its key in a hash map.
- Cutting a string at its last slash.
