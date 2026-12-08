Numbers arrive one at a time from a stream. At any moment, the median of the numbers so far is the value in the middle once they are sorted. When the count is even there are two middle values, and the median is their average.

Implement the class `MedianFinder`:

- `MedianFinder()` starts with no numbers.
- `add_num(num)` records one more integer, `num`.
- `find_median()` returns the median of every number recorded so far. It is a decimal when the count is even. An answer within 10^-5 of the true median is accepted.

## Constraints

- `-10^5 <= num <= 10^5`
- `find_median` is only called after at least one number has been added.
- `add_num` and `find_median` are called at most 5 * 10^4 times in total.
