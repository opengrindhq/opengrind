## Scan every record on each query

Keep a dictionary from timestamp to price. An update stores the price, replacing any earlier one for that timestamp. A query then looks through all the records: the latest price is the one at the largest timestamp, and the highest and lowest are the largest and smallest prices. This is correct, but each query costs time proportional to the number of records, so 100,000 calls can cost billions of steps.

## Two heaps with outdated entries skipped

The answers only need three things: the largest timestamp, and the largest and smallest prices. Keep the largest timestamp as updates arrive, so the latest price is a dictionary lookup.

For the extremes, keep a max-heap and a min-heap of (price, timestamp) pairs. Each update pushes one pair into each heap. A correction does not remove the old pair, which is now outdated. Instead, when a query reads the top of a heap, it checks the pair against the dictionary: if the timestamp no longer holds that price, the pair is popped and the check repeats. The first valid pair is the answer.

Walk through the second example. The updates give timestamp 2 the price 9, then timestamp 5 the price 4, then timestamp 2 the price 1. The max-heap holds (9, 2), (4, 5), (1, 2), and the min-heap holds (1, 2), (4, 5), (9, 2). For the maximum, the top (9, 2) is outdated because timestamp 2 now holds 1, so it is popped. The next top (4, 5) is valid, so the answer is 4. For the minimum, the top (1, 2) is valid, so the answer is 1. The latest timestamp is 5, so current is 4.

Complexity: each update pushes into two heaps, O(log n) each. Each pair is popped at most once, so the skipping adds up to O(log n) amortised per query. Space is O(n).
