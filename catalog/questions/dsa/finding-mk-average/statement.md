You build a running statistic over a stream of whole numbers. Create a class `MKAverage` with two numbers `m` and `k`, given when the object is made. It starts with an empty stream.

`add_element(num)` appends `num` to the stream.

`calculate_m_k_average()` returns the trimmed average of the last `m` numbers in the stream, rounded down. If the stream holds fewer than `m` numbers, return `-1`. Otherwise, take the last `m` numbers, remove the `k` smallest and the `k` largest of them (a value that appears more than once is removed one copy at a time), and return the average of what is left, rounded down to the nearest integer.

## Constraints

- `3 <= m <= 10^5`
- `1 <= 2 * k < m`
- `1 <= num <= 10^5`
- At most `10^5` calls are made to `add_element` and `calculate_m_k_average` in total.
