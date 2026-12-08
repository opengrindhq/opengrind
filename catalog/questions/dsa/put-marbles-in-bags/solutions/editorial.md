## Rank the cut costs and take the extremes

Look at the splits as a choice of cuts. Each cut sits between two neighbouring marbles, and it costs the sum of those two weights.

Every valid split has a score that is made of parts that never change. The first marble's weight and the last marble's weight each appear once in every score, so they add the same amount to the highest and the lowest score. They cancel out of the gap. What is left is the sum of the cut costs chosen, and a split with k pieces chooses k - 1 cuts.

So the gap is the largest possible total of k - 1 cut costs minus the smallest possible total of k - 1 cut costs. Rank all the cut costs. The largest total takes the top k - 1 of them, and the smallest takes the bottom k - 1. With one piece there are no cuts, so the gap is 0.

Walk through the first example, `[4, 1, 2, 6, 3]` with k = 3. The four cut costs are 5, 3, 8 and 9. Two cuts are needed. The two most expensive add to 9 + 8 = 17, and the two cheapest add to 3 + 5 = 8. The gap is 17 - 8 = 9.

Sorting the costs takes O(n log n) time. The sums after that take linear time. The space is O(n) for the costs. Totals can reach about two times ten to the ninth times a hundred thousand, so the sums need a 64-bit integer.
