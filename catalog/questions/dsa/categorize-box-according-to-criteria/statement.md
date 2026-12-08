A warehouse sorts boxes into four groups using their size and weight. You get the length, width and height of a box, plus its mass. Return a label for the box.

A box is bulky when at least one of its sides is 10000 or more, or when its volume is 1000000000 or more. The volume is length times width times height.

A box is heavy when its mass is 100 or more.

Return "Both" when the box is bulky and heavy. Return "Bulky" when it is bulky but not heavy. Return "Heavy" when it is heavy but not bulky. Return "Neither" when it is neither.

## Constraints

- 1 <= length, width, height <= 100000
- 1 <= mass <= 1000
