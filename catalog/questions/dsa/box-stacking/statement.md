You are given n box types. Box type i has a height `height[i]`, a width `width[i]` and a length `length[i]`.

Any box type may be used any number of times. Each box can be turned so that any of its three faces is the base. Its height is then the side that is not part of the base.

A box can be placed directly on top of another box only if both sides of its base are strictly smaller than the two sides of the base of the box underneath. A base may also be turned in its plane, so compare the smaller side with the smaller side and the larger side with the larger side. Each box in the stack picks its own base, so one type can appear more than once in a stack, turned differently each time.

Build the stack as tall as possible, and return its total height.

## Constraints

- `1 <= height.length <= 200`
- `width` and `length` have the same length as `height`
- `1 <= height[i], width[i], length[i] <= 10^4`
- No two box types have the same three sides, in any order.
