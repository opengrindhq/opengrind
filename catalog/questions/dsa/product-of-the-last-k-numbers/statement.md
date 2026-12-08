Design a class that takes in a stream of integers one at a time, and can report the product of the most recent ones.

Implement the `ProductOfNumbers` class:

- `ProductOfNumbers()` starts with an empty stream.
- `void add(int num)` puts `num` at the end of the stream.
- `int get_product(int k)` gives back the product of the final `k` entries. When this is asked, you can count on the stream having at least `k` entries.

Test inputs are chosen so that any run of adjacent entries has a product that fits in a 32-bit signed integer.

Aim for O(1) time per call.

## Constraints

- `0 <= num <= 100`
- `1 <= k <= 4 * 10^4`
- At most `4 * 10^4` calls in total are made to `add` and `get_product`.
- The product of any run of consecutive numbers fits in a 32-bit signed integer.
