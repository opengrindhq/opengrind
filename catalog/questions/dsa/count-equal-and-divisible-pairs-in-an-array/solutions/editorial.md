## Check every pair of positions

Each pair of positions `i < j` either counts or it does not. It counts when the two values are equal and `i * j` is a multiple of `k`. Check every pair and count the ones that pass.

Position 0 always gives a product of 0, and 0 is a multiple of every `k`. So an equal pair that includes position 0 always counts. The other pairs need the product test.

There are `n * (n - 1) / 2` pairs, so this takes O(n²) time and O(1) space. The limits keep `n` at 100, which is small enough for this to be the right answer.

Walk through `[6, 2, 6, 2, 2]` with `k = 2`. The 6s sit at positions 0 and 2. Their product is 0, so they count. The 2s sit at positions 1, 3 and 4. The pair (1, 3) has product 3, which 2 does not divide, so it misses. The pair (1, 4) has product 4, and the pair (3, 4) has product 12. Both count. The total is 3.
