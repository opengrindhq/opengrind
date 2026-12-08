## Try the two numbers on the first domino

The shared number must show on the first domino, so it is either the top half or the bottom half of that domino. There are only two candidates.

For a candidate `x`, first check that every domino shows `x` on one of its halves. A domino that shows neither can never be fixed, so the candidate fails. If every domino passes, count two things:

- the dominoes whose top is not `x`. Each one must be turned, and turning it brings `x` up. This is the cost of making the top row all `x`.
- the dominoes whose bottom is not `x`. This is the cost of making the bottom row all `x`.

The cheaper of the two is the cost for `x`. Keep the smallest cost over the two candidates, or return -1 if neither candidate passes the check.

The time is O(n): two candidates, each with a few passes over the dominoes. The space is O(1).

Walk through `tops = [3, 3, 1, 3]`, `bottoms = [1, 2, 3, 3]`. The first domino is (3, 1), so the candidates are 3 and 1.

- For 3, every domino shows 3 somewhere. The top row has one domino that is not 3, so the top costs 1. The bottom row has two dominoes that are not 3, so it costs 2. The cost for 3 is 1.
- For 1, the second domino (3, 2) shows neither 1 nor 2, so 1 fails.

The answer is 1.
