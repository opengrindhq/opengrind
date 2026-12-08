## Cut table over every cut position

Let `best[i]` be the smallest largest sum for the first `i` numbers, using the parts counted so far. Start with zero parts, where only the empty prefix is possible. For each new part, try every earlier position `p` as the place where the previous parts end. The new best for prefix `i` is the smallest value of the larger of the old best at `p` and the sum of the numbers from `p` to `i`.

This is correct, but it tries every pair of positions for each of up to 50 parts: O(k·n²) time, O(n) space. At the largest sizes that is tens of millions of steps. It is a fair first answer, but the search below does far less work.

## Search the cap, check each cap greedily

The answer is at least the largest number and at most the sum of all numbers. Pick a guess in between. Walk the array once: fill the current part while it stays at or below the guess, and start a new part when the next number would push it over. Count the parts. If the count is at most `k`, the guess works. Then a smaller guess might work too, so search lower. If the count is more than `k`, search higher.

The greedy pass gives the fewest parts any split can have under that cap. If it uses fewer than `k`, split some part further: each cut only lowers sums, and `k` is at most the length, so exactly `k` parts is always reachable. A larger guess never needs more parts, so the working guesses form a range that ends at the answer. Halving the range finds the smallest working guess in about 30 checks, since the sum is at most 10^9. Each check is one pass: O(n log(sum)) time, O(1) space.

Take `[4, 8, 1, 6, 3]` with `k = 2`. The range is 8 to 22. The guess 15 needs two parts, so search lower, and the range becomes 8 to 15. The guess 11 needs three parts, so search higher, giving 12 to 15. The guess 13 needs two parts, and the guess 12 also needs two. The answer is 12.
