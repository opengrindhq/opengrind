Base -2, often called negabinary, writes integers, negative ones too, with only the digits 0 and 1. Places are counted from the right, starting at 0, and a 1 in place `p` is worth `(-2)^p`. So the rightmost place is worth 1, the next place is worth -2, the one after that is worth 4, and so on.

You get two negabinary numbers as arrays of digits, most significant digit first. Return their sum as an array of digits in the same format.

For example, `[1,0,1,1]` stands for `(-2)^3 + (-2)^1 + (-2)^0 = -9`. The picture below shows the two arrays of the first example, with what each place is worth.

<figure data-figure="question"></figure>

Each array has no leading zeros: it is either `[0]`, or its first digit is 1. The answer follows the same rule, so zero is written `[0]`.

## Constraints

- `1 <= arr1.length, arr2.length <= 1000`
- Each digit is 0 or 1.
- Each array has no leading zeros: it is `[0]`, or it starts with 1.
