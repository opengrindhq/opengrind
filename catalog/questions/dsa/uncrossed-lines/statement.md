You are given two rows of numbers, `nums1` on top and `nums2` below it. Each row is read from left to right.

You may draw lines between the rows. A line joins one number in the top row to one number in the bottom row, and it must follow these rules:

- The two numbers it joins are equal.
- Each number belongs to at most one line.
- Lines never cross. If one line joins top position `i` to bottom position `j`, then every other line that starts at a top position after `i` must end at a bottom position after `j`.

Return the largest number of lines you can draw.

## Constraints

- `1 <= nums1.length, nums2.length <= 500`
- `1 <= nums1[i], nums2[j] <= 2000`
