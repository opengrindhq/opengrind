## Check every group of three

The simplest way is to try every group of three soldiers at positions `i < j < k` and count the ones whose ratings rise (`a < b < c`) or fall (`a > b > c`). That is correct, but there are about 1.7 × 10^8 groups for 1,000 soldiers, so O(n³) time is too slow in Python. Constant extra space.

## Count the teams around each middle soldier

Every team has a middle soldier, `j`. A rising team needs a lower soldier to the left of `j` and a higher soldier to its right. A falling team needs a higher soldier on the left and a lower one on the right. For a fixed `j`, the left and right choices don't affect each other, so the teams with `j` in the middle are the products of those counts.

So, for each `j`, count the lower and higher soldiers on each side, and add `lower-left × higher-right` and `higher-left × lower-right`. Summing over all `j` gives the answer, with each team counted once, at its middle soldier.

On the example `[9, 4, 6, 2]`, take the middle `j = 1` (rating 4). To its left is 9, which is higher, and to its right are 6 (higher) and 2 (lower). The higher-left and lower-right choices give 1 × 1 = 1, the team 9, 4, 2. Take the middle `j = 2` (rating 6). To its left are 9 (higher) and 4 (lower), and to its right is 2 (lower). The higher-left and lower-right choices give 1 × 1 = 1, the team 9, 6, 2. The other products are 0, so the total is 2.

Time is O(n²): one pass over the soldiers for each middle. Space is O(1).
