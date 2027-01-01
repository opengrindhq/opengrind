A bag can hold `capacity` gifts, and it starts full.

People ask for gifts one after another. For each demand `d`, in order:

- If `d` is more than the gifts in the bag, the demand is invalid. Its output is -1, and the bag doesn't change.
- Otherwise `d` gifts are taken out. If fewer than `threshold` gifts are left, the bag refills to `capacity` at once. The output is the number of gifts in the bag after that.

<figure data-figure="question"></figure>

Return the list of outputs, one for each demand, in order.

## Constraints

- `1 <= threshold <= capacity <= 10^9`
- `1 <= demands.length <= 10^5`
- `1 <= demands[i] <= 10^9`, so a demand can be larger than `capacity`.
