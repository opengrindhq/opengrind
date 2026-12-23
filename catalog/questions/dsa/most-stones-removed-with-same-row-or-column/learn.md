## Pattern

Link things that share a property, then count the separate groups. Here stones are linked through the rows and columns they lie on, and union-find counts the groups.

## Key insight

A group of linked stones can always be cleared down to one stone, and never further. So the answer is the number of stones minus the number of groups. Each stone joins one row to one column, so the groups can be counted without comparing stones.

## Questions that lead there

1. Show `question`. Which stones could go first, and which one can never go?
2. On `[[3, 1], [3, 4], [7, 4]]`, what happens if you take the middle stone first? What if you take an end first?
3. Start at one stone and go from partner to partner. Which stones can you reach? Show `walk`, then step through it.
4. Each blue stone points at the one that found it. In what order can you take the blue stones off, so that each still has a partner?
5. Why can't the last stone of a group go?
6. So how many stones stay, over the whole plane?
7. The walk compares every stone with every other. Where do two partners always meet?
8. If rows and columns are the boxes, what does one stone do to them? Show `join`, then step through it.
9. At `(0, 1)`, two groups become one. At `(2, 0)`, nothing changes. Why?

## Traps

- **Checking only rows.** Ask: "What about two stones in the same column?" Let them run `column-pair`.
- **Counting every stone that has a partner.** Ask: "How many stones are left in a pair?" Let them run `row-pair`.
- **Giving row 0 and column 0 the same node.** Ask: "Are a row and a column with the same number the same place?" Let them run `row-column-mixup`.
- **Removing stones in any order.** Ask what is left of the first example, `example-1`, when the middle stone goes first.

## Prerequisites

- Sets and maps.
- Walking a graph from one node to everything it reaches.
- A group of linked things, and joining two groups into one.
