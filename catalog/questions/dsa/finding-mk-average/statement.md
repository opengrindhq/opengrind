Numbers arrive one at a time in a stream. At any moment you may be asked for the average of the last `m` of them, with the `k` smallest and the `k` largest left out.

Implement the class `MKAverage`:

- `MKAverage(m, k)` starts with an empty stream.
- `add_element(num)` adds the integer `num` to the end of the stream. It returns nothing.
- `calculate_m_k_average()` looks at the last `m` numbers. It leaves out the `k` smallest and the `k` largest, and returns the average of the rest, rounded down to an integer. If the stream holds fewer than `m` numbers, it returns `-1`.

Values can repeat. Each copy counts as its own number, so leaving out one 3 keeps any other 3.

<figure data-figure="question"></figure>

## Constraints

- `3 <= m <= 10^5`
- `1 <= 2 * k < m`
- `1 <= num <= 10^5`
- At most `10^5` calls in all are made to `add_element` and `calculate_m_k_average`.
