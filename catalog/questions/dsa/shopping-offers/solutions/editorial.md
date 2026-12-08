## Try every bundle, no memory

Price the needs one piece at a time as a starting total. Then try each bundle that fits in what is still needed: take it, and add its price to the cheapest way of finishing the rest. The answer is the lowest total found. Because the search asks the same question for the same leftover basket many times, its running time grows exponentially with the number of bundles a plan can use.

## Cache the cheapest total for each basket of needs

What is still needed fully describes the rest of the problem. The cheapest way to finish a basket does not depend on how it was reached. So the first time a basket is solved, store its answer under the basket. Every later visit returns the stored answer.

Take the example with `price = [3, 4]`, bundles `[2, 1, 5]` and `[0, 3, 6]`, and `needs = [2, 3]`. The start is the basket `(2, 3)`, which costs 18 singly. The bundle `[0, 3, 6]` fits, leaving `(2, 0)`, which costs 6. That path totals 12. The bundle `[2, 1, 5]` also fits, leaving `(0, 2)`, which costs 8, for 13. The cache keeps both answers, and the lowest, 12, is the answer.

There are at most the product of `needs[i] + 1` baskets, and each one tries every bundle once. So the time is O(S * k * n), where S is the number of baskets reached, k is the number of bundles and n is the number of kinds (each fit check looks at every kind). The cache takes O(S * n) space.
