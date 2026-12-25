You get the `length`, `width` and `height` of a box and its `mass`, all integers. Return the label the box gets.

- A box is **bulky** when any one of its sides is 10000 or more, or when its volume is 1000000000 (one billion) or more. The volume is `length × width × height`.
- A box is **heavy** when its mass is 100 or more.

<figure data-figure="question"></figure>

Return one of these four strings:

- `"Both"` when the box is bulky and heavy
- `"Bulky"` when it is bulky but not heavy
- `"Heavy"` when it is heavy but not bulky
- `"Neither"` when it is neither

## Constraints

- `1 <= length, width, height <= 100000`
- `1 <= mass <= 1000`
