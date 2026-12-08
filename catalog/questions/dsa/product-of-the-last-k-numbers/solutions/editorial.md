## Multiply the last k numbers on each query

Keep every number in a list. A `get_product(k)` call multiplies the last k of them. This is correct, since the answer is exactly that product. But each query costs O(k), so long windows over a long stream do a very large amount of work.

## Running products that restart at each zero

Keep a list that starts with 1. Each new number that is not zero adds one entry: the last entry times the new number. The last entry is then the product of every number since the last zero.

A window of the last k numbers has a product equal to the last entry divided by the entry k places before it. If k is at least the number of entries in the list, the window reaches past the last zero, so the answer is 0. Adding a zero resets the list to just the leading 1.

On the first example, `7, 0, 2, 3`, the list goes 1, then 1, 7, then back to 1 at the zero, then 1, 2, then 1, 2, 6. For a window of 2, take the last entry, 6, and divide by the entry two places back, which is 1. The answer is 6. For a window of 3, k is 3 and the list has 3 entries, so the window holds the zero and the answer is 0.

Each `add` and each `get_product` does a fixed amount of work, so both are O(1). The list holds one entry per number since the last zero, so the space is O(n).
