## Pattern

Walking a tree of parent and child rows one level at a time, carrying a total down each branch.

## Key insight

Each member's chain total is the total of the member above them plus their own pay. So you can build every total from the row above it, one level at a time. Nothing needs to know the depth in advance.

## Questions that lead there

1. In the example, who sits directly under Ines, and who sits under them?
2. What is Kofi's chain total? Which members did you add up to get it?
3. Can you write a fixed set of joins that reaches Kofi? How many joins did you need?
4. What happens to a member whose chain is four levels deep, when your query only goes two levels?
5. The top member has the smallest id in the example. What in the table tells you who the top is?
6. Suppose a direct report of the top has nobody under them. Does that member still belong in the result?
7. If you go down one level at a time from the top, what do you need to carry along as you go?

## Traps

- **Stopping after two levels.** The query reaches the top's children and grandchildren, then stops. Ask: "How far down does your join reach on a chart four levels deep?" Let them run `uneven-depth`.
- **Dropping leaves under the top.** The walk starts only from managers, so a direct report with nobody under them vanishes. Ask: "Does every direct report of the top appear in your result?" Let them run `leaf-under-top`.
- **Picking the top by id.** The smallest id is taken as the top member. Ask: "What in the table marks the top member?" Let them run `top-not-first-id`.

## Prerequisites

- Joining a table to itself on a key.
- Summing values along a chain of rows.
- The idea that a superior is one row and a report is another.
- Reading a NULL as no value at all.
