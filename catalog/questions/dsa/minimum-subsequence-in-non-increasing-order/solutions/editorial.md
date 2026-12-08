## Largest first

The fewest numbers that can win are the largest ones. So sort the numbers from the largest down to the smallest, then add them one at a time. Keep a running total, and compare it with the sum of the numbers not yet added. The first time the running total is strictly more, stop. The numbers you added are the answer, already in the order the problem asks for.

Why this works: a choice of k numbers has a sum at most the sum of the k largest numbers. So if any choice of k numbers wins, the k largest win too. The first size that wins is therefore the smallest possible. Among winning picks of that size, the k largest also have the biggest sum, so they are the answer.

Walk through the first example, `nums = [6, 1, 4, 9, 2]`. The total is 22.

| Added so far | Running total | Rest | Strictly more than the rest? |
|---|---|---|---|
| 9 | 9 | 13 | no |
| 9, 6 | 15 | 7 | yes, stop |

The answer is `[9, 6]`.

Complexity: sorting takes O(n log n) time. The sorted copy takes O(n) space.
