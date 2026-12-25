Numbers arrive one at a time. Design a class that stores them and can give the product of the most recent ones at any moment.

Implement the `ProductOfNumbers` class:

- `ProductOfNumbers()` starts with an empty stream.
- `void add(int num)` puts `num` at the end of the stream.
- `int get_product(int k)` returns the product of the last `k` numbers in the stream. The stream always holds at least `k` numbers when this is called.

<figure data-figure="question"></figure>

Aim for O(1) time per call.

## Constraints

- `0 <= num <= 100`
- `1 <= k <= 4 * 10^4`
- At most `4 * 10^4` calls in total are made to `add` and `get_product`.
- The product of any run of consecutive numbers in the stream fits in a 32-bit signed integer.
