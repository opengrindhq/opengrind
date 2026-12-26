You are given a list of `N` integers, in any order. Values may repeat. Find three things about the list.

- The **mean** is the sum of the values divided by `N`.
- The **median** is the middle value once the values are in order. When `N` is even there are two middle values, and the median is their average.
- The **mode** is the value that appears most often. If several values tie, the mode is the smallest of them.

<figure data-figure="question"></figure>

The mean and the median are not always whole numbers. So write each one as a fraction `P/Q` in lowest terms: `Q` is positive, and no number above 1 divides both `P` and `Q`. A whole number is written over 1, so 5 is `5/1` and zero is `0/1`.

Return a list of five integers, in this order: the mean's `P`, the mean's `Q`, the median's `P`, the median's `Q`, and the mode.

## Constraints

- `1 <= N <= 100000`
- `0 <= nums[i] <= 10000`
