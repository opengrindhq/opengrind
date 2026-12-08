Alice and Bob each have some boxes of candy. Alice's boxes are listed in `alice_sizes`, and Bob's are listed in `bob_sizes`. Each number is how many candies that box holds. The two totals are different.

They want to trade exactly one box each, so that afterwards they both hold the same total.

Return `[a, b]`, where `a` is the size of the box Alice gives away and `b` is the size of the box Bob gives away. If more than one trade works, any one of them is accepted. The input always has at least one working trade.

## Constraints

- `1 <= alice_sizes.length, bob_sizes.length <= 10^4`
- `1 <= alice_sizes[i], bob_sizes[j] <= 10^5`
- The two totals are different.
- At least one working trade exists for the input.
