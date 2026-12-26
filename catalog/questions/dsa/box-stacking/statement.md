You are given n box types. Box type i has a height `height[i]`, a width `width[i]` and a length `length[i]`.

You have as many boxes of each type as you like, and you can turn each box any way before you place it. The two sides it lies on make its base, and the third side is its height in the stack.

A box can go directly on top of another only if its base is strictly smaller on both sides: its shorter base side is less than the shorter base side of the box below, and its longer base side is less than the longer one below. Equal sides don't count as smaller.

One type can appear more than once in a stack, turned a different way each time.

Build the tallest stack you can, and return its total height.

<figure data-figure="question"></figure>

## Constraints

- `1 <= height.length <= 200`
- `width` and `length` have the same length as `height`
- `1 <= height[i], width[i], length[i] <= 10^4`
- No two box types have the same three sides, in any order.
