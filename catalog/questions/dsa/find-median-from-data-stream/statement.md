Numbers arrive one at a time. After any of them, you may be asked for the median of all the numbers so far.

The median is the middle number once the numbers are sorted. When there is an even count of numbers, there are two in the middle, and the median is their average.

Write a class `MedianFinder`:

- `MedianFinder()` starts with no numbers.
- `add_num(num)` adds the integer `num` and returns nothing. Numbers can be negative and can repeat.
- `find_median()` returns the median of every number added so far, as a decimal. An answer within 10^-5 of the true median is accepted.

A test's first call makes the `MedianFinder`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `-10^5 <= num <= 10^5`
- `find_median` is only called after at least one number has been added.
- At most `5 * 10^4` calls in total to `add_num` and `find_median`.
