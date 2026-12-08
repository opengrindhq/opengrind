A nested list holds integers and other nested lists. Each entry of a list is an item: either an integer or a list.

An item in the input's top-level list is at depth 1. An item inside a list whose item is at depth `d` is at depth `d + 1`. Let `D` be the largest depth of any item, empty lists included.

An integer at depth `d` has weight `D - d + 1`. Numbers near the top weigh the most, and the deepest ones weigh 1.

Return the sum of each integer times its weight. If the input has no integers, return 0.

## Constraints

- There are at most `10^4` integers in total, and each one is from `-100` to `100`
- No item is deeper than depth `50`
