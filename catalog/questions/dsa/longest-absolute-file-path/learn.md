## Pattern

Read a nested listing in order, and carry the information of each parent down to its children.

## Key insight

A line's full path is its parent's full path, plus a slash, plus its own name. So the only thing a line needs from above is the length of its parent's path. Keep those lengths for the current chain of ancestors, cut them back when the depth drops, and every line can be measured in one step.

## Questions that lead there

1. Write out the full path for one file in the example by hand. How many slashes does it have?
2. Does a line's path depend on the lines before it, or only on its parent?
3. When the depth drops from 3 to 1, which earlier lengths are still valid?
4. How can you keep the parent's length for each depth so that finding it is quick?

## Traps

- **Leaving out the slashes.** Ask how many slashes a path with three names has. Let them run `nested-one-file`.
- **Counting directories as answers.** Ask what the question asks for. Let them run `long-empty-dir`.
- **Stripping every space, not only tabs, when reading the depth.** Ask whether a name can start with a space. Let them run `space-led-name`.
- **Using the latest directory instead of the parent.** Ask whether the most recent directory is always the file's parent. Let them run `stale-sibling-trap`.

## Prerequisites

- Reading text line by line, and counting leading characters.
- Lists or arrays used as a stack, with push, pop and truncation.
- Depth-first thinking about trees: a child's data comes from its parent.
