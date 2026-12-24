## Pattern

A stack that holds one path length for each open directory, while the listing is read in order.

## Key insight

A line's path is its parent's path, a slash and its own name, so the parent's length is all it needs from above. A line at depth `d` finishes every earlier line at depth `d` or deeper. Drop those lengths, and the last one left is the parent's.

## Questions that lead there

1. Show `question`. Which directory is `beach.jpg` inside, and how can you tell from the tabs?
2. Write out the path to `beach.jpg`. How many slashes does it have, and do they count?
3. How would you build the path for every line? Show `whole-paths`, then step through it.
4. Look at the blue names. Which part of each path was already written on an earlier row?
5. We only return a length. What is the least you need to know about the parent?
6. A line at depth 1 arrives. Which earlier lines can still get something inside them?
7. So which lengths can you drop, and whose is the last one left? Show `one-length`, then step through it.
8. At `photo`, why do two lengths go at once?
9. Why is a file's length never kept?
10. Is the latest directory always the parent? Show `latest-directory`, then step through it.
11. What does a line with no tabs add its name to?

## Traps

- **Leaving out the slashes.** Ask how many slashes a path with two names has. Let them run `nested-one-file`.
- **Adding a slash at the top level.** Ask what stands before a name with no tabs. Let them run `one-file-at-root`.
- **Counting directories as answers.** Ask what the path must lead to. Let them run `long-empty-dir`.
- **Using the latest directory instead of the parent.** Ask which line above is one depth less. Let them run `stale-sibling-trap`.
- **Never dropping old lengths.** Ask what a line two levels back should do to the lengths kept. Let them run `example-4`.
- **Stripping spaces along with the tabs.** Ask whether a name can start with a space. Let them run `space-led-name`.

## Prerequisites

- Splitting text into lines, and counting the characters at the start of a line.
- A list you add to and take from at one end.
