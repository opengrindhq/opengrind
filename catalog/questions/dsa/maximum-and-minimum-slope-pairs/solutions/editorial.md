## Scan once and compare slopes by cross-multiplying

Each neighbouring pair gives one slope, a rise over a run. Walk the pairs once, from the first to the last, and keep two records: the best slope so far and the worst slope so far, each with the number of its pair.

To compare two slopes without dividing, make both runs positive, then compare the cross products. A rise `dy` over run `dx` is larger than another rise `hiDy` over run `hiDx` exactly when `dy * hiDx` is larger than `hiDy * dx`. Integers keep these products exact, so no rounding can make two different slopes look equal.

Replace a record only on a strict comparison. That way a tie keeps the earlier pair, as the task asks.

Take the example `[[0, 0], [1, 2], [3, 3], [4, -1]]`. Pair 0 has rise 2 and run 1. Pair 1 has rise 1 and run 2, which is smaller than pair 0, so the best stays at pair 0 and the worst becomes pair 1. Pair 2 has rise -4 and run 1, which is smaller still, so the worst becomes pair 2. The answer is `[0, 2]`.

Time is O(n), one pass over the pairs, and space is O(1). The products reach about `4 * 10^18`, so they need 64-bit integers in C++ and Java, and BigInt in JavaScript.
