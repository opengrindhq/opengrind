## Scan the last K stairs

Keep a list `best` where entry i is the least total cost to reach stair i. Stair 0 costs nothing. For each later stair, try every earlier stair the frog could jump from, which is any stair from up to k back to the one just before it. Add that jump's cost to the earlier stair's total, and keep the smallest.

It is correct because the frog only moves forward. Every route to stair i ends with a jump from some earlier stair j, so the cheapest route to i is the cheapest route to j plus that jump, for the best j. Every earlier total is finished before stair i is reached, so one pass from left to right fills in everything.

Time `O(n * k)`, space `O(n)`.

Walkthrough of Example 1, with heights [5, 1, 4, 2, 6] and k = 2. The answer is the total at the last stair.

| Stair | Height | Earlier stairs it can jump from | Cheapest total | Kept |
| --- | --- | --- | --- | --- |
| 0 | 5 | none, the start | 0 | 0 |
| 1 | 1 | 0 | 0 + 4 | 4 |
| 2 | 4 | 0, 1 | min(0 + 1, 4 + 3) | 1 |
| 3 | 2 | 1, 2 | min(4 + 1, 1 + 2) | 3 |
| 4 | 6 | 2, 3 | min(1 + 2, 3 + 4) | 3 |

The last row gives 3. The route is stair 0, then stair 2, then stair 4. The first jump costs 1 and the second costs 2.
