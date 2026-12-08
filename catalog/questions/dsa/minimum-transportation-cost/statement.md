Each item has a weight and a category, which is 0 or 1. The weights and categories come as two arrays of the same length: `weights[i]` is the weight of item `i`, and `categories[i]` is its category.

Form pairs so that every item is in exactly one pair, and each pair holds one item of category 0 and one item of category 1. The cost of a pair is the larger of its two weights.

Return the smallest possible total cost of all the pairs, or -1 if no such pairing exists.

## Constraints

- `1 <= weights.length <= 10^5`
- `categories.length` equals `weights.length`
- `0 <= weights[i] <= 10^9`
- `categories[i]` is 0 or 1
