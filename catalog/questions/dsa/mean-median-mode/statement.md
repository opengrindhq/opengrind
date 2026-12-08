You are given a list of `N` integers. Find three things about it.

The mean is the sum of the values divided by `N`. The median is the middle value once the values are in order. When `N` is even there are two middle values, and the median is their average. The mode is the value that appears most often. If several values tie for the most appearances, the mode is the smallest of them.

The mean and median are not always whole numbers, so write each one as a fraction `P/Q` in lowest terms, with `Q` positive. A value of zero is written as `0/1`. Return a list of five integers: the mean's `P`, the mean's `Q`, the median's `P`, the median's `Q`, and the mode.

## Constraints

- `1 <= N <= 100000`
- `0 <= nums[i] <= 10000`
