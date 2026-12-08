## Compare the four edges

Look at the x-axis first. The two spans `[rec1[0], rec1[2]]` and `[rec2[0], rec2[2]]` share a positive length exactly when `rec1[0] < rec2[2]` and `rec2[0] < rec1[2]`. Each span starts strictly before the other one ends. The same two comparisons on the y-axis give `rec1[1] < rec2[3]` and `rec2[1] < rec1[3]`.

The rectangles overlap when all four hold. The test is strict, so spans that only meet at one end point do not count. Nothing is built, so this takes O(1) time and O(1) space.

On the first example, `rec1 = [0, 0, 5, 5]` and `rec2 = [4, 4, 9, 9]`:

| Check | Values | Holds? |
|---|---|---|
| `rec1[0] < rec2[2]` | 0 < 9 | yes |
| `rec2[0] < rec1[2]` | 4 < 5 | yes |
| `rec1[1] < rec2[3]` | 0 < 9 | yes |
| `rec2[1] < rec1[3]` | 4 < 5 | yes |

All four hold, so the rectangles overlap in the square from 4 to 5 on both axes.

On the second example, `rec1 = [0, 0, 3, 3]` and `rec2 = [3, 1, 6, 2]`, the check `rec2[0] < rec1[2]` is `3 < 3`, which fails. The rectangles only share the edge at x = 3, so they do not overlap.
