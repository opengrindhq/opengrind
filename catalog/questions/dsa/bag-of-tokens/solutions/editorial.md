## Sort, then spend from both ends

Think of two moves. Spending a token face-up buys one point for its value in power. Selling a token face-down gives back its value in power for one point. A cheap token is the best to spend, because it gives a point for little power. An expensive token is the best to sell, because it gives back the most power for one point.

So sort the tokens, and keep two pointers: one at the cheapest unplayed token and one at the most expensive. At each step, if the power covers the cheapest token, spend it face-up. Otherwise, if you have a point to give up and there is a token left above the cheapest, sell the most expensive one face-down. If neither move is possible, stop. Keep the best score seen along the way. A version that also sells the last token left in the bag ends lower than its best, so tracking the best keeps you safe.

Sorting costs O(n log n) time and O(n) space for the sorted copy. The walk is linear.

On the first example, `tokens = [30, 10, 60]` and `power = 25`:

- Sorted: 10, 30, 60. The 10 is affordable, so spend it. Power 15, score 1. Best 1.
- The 30 is not affordable, and selling needs a point. The score is 1, so sell the 60. Power 75, score 0.
- Now the 30 is affordable, but only one token is left, so spend it. Power 45, score 1. Best stays 1.
- Answer: 1.
