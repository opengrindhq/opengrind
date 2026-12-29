Each item has a weight and a category, which is 0 or 1. They come as two arrays of the same length: `weights[i]` is the weight of item `i`, and `categories[i]` is its category.

Put the items into pairs. Every item must be in exactly one pair, and each pair must hold one item of category 0 and one item of category 1. The cost of a pair is the larger of its two weights.

<figure data-figure="question"></figure>

Return the smallest possible total cost of all the pairs, or -1 if the items can't all be paired this way.

## Constraints

- `1 <= weights.length <= 10^5`
- `categories.length` equals `weights.length`
- `0 <= weights[i] <= 10^9`
- `categories[i]` is 0 or 1
