## Try every set of dividers

There are `n - 1` positions where a divider can go, so there are 2^(n-1) divider sets. For each one, cut the corridor and check that every section holds exactly two seats. This is always right, but it is exponential: O(2^n · n) time. It only works for very short corridors.

## Multiply the choices in each gap

Start with the seats. Sections take seats in pairs, so the second seat of each pair closes a section and the first seat of the next pair opens one. The only place a divider can go is in the gap between a closing seat and an opening seat, and that gap holds some plants. If it holds `p` plants, the divider has `p + 1` places: right after the closing seat, or after any one of the plants.

Gaps inside a section never take a divider, and the gaps before the first seat or after the last seat never take one either. Choices in different gaps don't affect each other, so the total is the product of `p + 1` over all the gaps between sections, taken modulo 10^9 + 7.

Two rules come from this. If the seat count is zero or odd, no split works. Otherwise, the answer is the product.

Walk through `SPSPSS`, which has four seats:

- `S` (seat 1). Opens the first section.
- `P`, then `S` (seat 2). Closes the first section.
- `P`, then `S` (seat 3). The gap before it holds 1 plant, so 2 places for a divider. Ways so far: 2.
- `S` (seat 4). It shares a section with seat 3, so no divider can go between them. Ways stay at 2.

The answer is 2. One pass with two counters and one product: O(n) time, O(1) space.
