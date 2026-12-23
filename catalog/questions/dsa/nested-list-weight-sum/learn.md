## Pattern

Recursion over a structure that contains itself, a depth-first search that passes its depth down.

## Key insight

Every number in a list has that list's depth, and a list inside it is exactly one deeper. So give each list its own walk, and hand it the depth.

## Questions that lead there

1. Show `question`. Which lists enclose the 4? Which lists enclose the 1?
2. So what does each of them add? Show `enclosing`, then step through it.
3. The 2 and the 3 are in the same list. Do we need to count the lists around each of them?
4. If we know a list's depth, what is the depth of a list inside it?
5. While walking a list, what do we do with a number? What do we do with a list?
6. What should the walk of an inner list hand back? Show `walk`, then step to where the first list ends.
7. The next item is the 4. What depth does it get, and who remembered it? Step through the rest.
8. What if we kept one shared depth for the whole walk? Show `shared-depth`, then step through it.
9. How many calls can be waiting at once?

## Traps

- **One shared depth counter.** Ask: "When a list ends, what depth should the next number get?" Let them run `sibling-after-deep`.
- **One weight for all.** Multiplying the whole sum by the deepest depth. Ask: "Does the 1 in `[1, [2]]` care how deep the 2 is?" Let them run `max-depth-everywhere`.
- **Starting the depth at 0.** Ask how many lists enclose a number in the outer list. Let them run `single-number`.
- **Dropping what the inner walk returns.** Ask where the inner list's total goes when its call ends. Let them run `example-1`.

## Prerequisites

- A function that calls itself, and that each call has its own variables.
- Telling an integer item apart from a list item.
