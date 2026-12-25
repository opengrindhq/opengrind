Alice and Bob each have some boxes of candy. `alice_sizes` lists how many candies each of Alice's boxes holds, and `bob_sizes` does the same for Bob. Their totals are different.

They trade one box each, so that both end with the same total. Return `[a, b]`, where `a` is the size of the box Alice gives and `b` is the size of the box Bob gives.

At least one such trade always exists. If more than one works, return any of them. Sizes can repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= alice_sizes.length, bob_sizes.length <= 10^4`
- `1 <= alice_sizes[i], bob_sizes[j] <= 10^5`
- The two totals are different.
- At least one trade makes the totals equal.
