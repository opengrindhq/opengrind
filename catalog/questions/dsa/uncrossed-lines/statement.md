You are given two rows of numbers, `nums1` on top and `nums2` below it.

You may draw lines between the rows. Each line joins one number in the top row to one number in the bottom row, and:

- The two numbers it joins are equal.
- Each number is on at most one line.
- No two lines cross. If one line joins top position `i` to bottom position `j`, a line from a later top position must end at a later bottom position.

<figure data-figure="question"></figure>

A number may appear more than once in a row. Return the largest number of lines you can draw, or `0` if no line fits.

## Constraints

- `1 <= nums1.length, nums2.length <= 500`
- `1 <= nums1[i], nums2[j] <= 2000`
