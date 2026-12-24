You get a nested list. Each item in it is either an integer or another list, which can hold integers and lists in the same way. In code, each item is an object that can tell you which of the two it is.

An item directly in the input list is at depth 1. An item inside a list is one deeper than that list. Empty lists are items too, so they have a depth.

Let `D` be the largest depth of any item. An integer at depth `d` has weight `D - d + 1`. So integers at the largest depth weigh 1, and those nearer the top weigh more.

Multiply each integer by its weight, and return the sum of the results. If there are no integers, return 0.

<figure data-figure="question"></figure>

## Constraints

- There are at most `10^4` integers in total.
- `-100 <= value <= 100` for every integer.
- No item is deeper than depth `50`.
