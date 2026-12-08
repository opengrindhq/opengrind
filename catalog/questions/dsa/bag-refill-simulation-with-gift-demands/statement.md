The bag starts full with `capacity` gifts.

Demands come in order. For each demand `d`:

- If `d` is more than the gifts currently in the bag, the demand is invalid. Output -1 and leave the bag unchanged.
- Otherwise take `d` gifts out of the bag. If fewer than `threshold` gifts remain, the bag refills to `capacity`.
- Output the number of gifts in the bag after this demand.

Return the list of outputs, one for each demand, in order.

## Constraints

- `1 <= threshold <= capacity <= 10^9`
- `1 <= demands.length <= 10^5`
- `1 <= demands[i] <= 10^9`
