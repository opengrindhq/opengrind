## Pattern

Group the positions of each value, then compare the spans of the groups that matter most.

## Key insight

A piece that keeps the top count must hold every copy of some value that reaches the top count. The shortest such piece for a value runs from its first copy to its last copy. Only values with the top count need checking.

## Questions that lead there

- What is the top count of a list, and which values reach it?
- For one value, where does the shortest piece have to start and stop?
- If two values tie for the top count, how do you choose between them?

## Traps

- Taking the first value that reaches the top count ignores ties. It fails on `tie-first-value`.
- Returning the top count instead of a length ignores spread-out copies. It fails on `zeros-spread`.

## Prerequisites

- Hash maps for counting and for storing positions.
- The difference between a contiguous piece and any subset of entries.
