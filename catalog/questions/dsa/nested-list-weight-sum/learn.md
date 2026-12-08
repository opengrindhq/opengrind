## Pattern

A recursive walk over a tree of lists, where each node passes its own depth to its children.

## Key insight

A number's weight is set by the lists that enclose it, not by the lists elsewhere. So the depth is passed down as you enter a list and goes back up when you leave it.

## Questions that lead there

1. What is a number's weight, in terms of the lists around it?
2. If you enter a list, what changes for the numbers inside it?
3. When the walk leaves that list, what depth should the next number at the outer level use?
4. Does the deepest list in the whole structure decide every number's weight?
5. What would you pass to the walk for each list it enters?

## Traps

- **One shared depth counter.** Ask: "What depth should a number after a deep list use?" Let them run `sibling-after-deep`.
- **One weight for all.** Ask: "Does each number have its own depth?" Let them run `max-depth-everywhere`.
- **Starting the depth at zero.** Ask what depth the numbers in the outer list have. Let them run `single-number`.

## Prerequisites

- Recursion over a structure that contains itself.
- Telling an integer apart from a list.
