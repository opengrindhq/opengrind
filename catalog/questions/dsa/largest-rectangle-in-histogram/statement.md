Some bars stand side by side with no gaps, and each bar is one unit wide. Bar `i` is `heights[i]` units tall.

Choose one or more neighbouring bars. The largest rectangle that fits under them, across their full width, is as wide as the number of bars and as tall as the shortest one.

Return the largest area such a rectangle can have. If every bar has height 0, the answer is 0.

In the picture, which neighbouring bars would you choose?

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(heights) <= 10^5`
- `0 <= heights[i] <= 10^4`
