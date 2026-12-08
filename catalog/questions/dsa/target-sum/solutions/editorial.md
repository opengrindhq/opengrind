## Try every sign pattern

Each number gets a plus or a minus, so there are 2 to the power n patterns. Walk through them one number at a time, and at the end compare the running total with the target. Counting every match is correct. It takes O(2^n) time and O(n) space for the recursion, With at most 20 numbers that is about a million patterns, so it still runs here, but the work doubles with every extra number.

## Count the plus side

Let P be the total of the numbers with a plus sign and N the total of the rest. Then P + N is the total of all the numbers, and P − N is the signed total. Setting P − N to the target gives P = (total + target) / 2. If that is not an integer, or if the target is further from zero than the total, no pattern works and the answer is 0.

So the task becomes: count the ways to choose some of the numbers that add up to P. Keep a table `ways` where `ways[s]` counts the choices that reach s, starting with `ways[0] = 1`. For each number `x`, go from P down to `x` and add `ways[s - x]` to `ways[s]`. Going down keeps each number used at most once. A zero adds every entry to itself, which doubles the count, as it should.

Walkthrough on the numbers 2, 3, 1 with a target of 0. The total is 6, so P = 3. The table for sums 0 to 3 starts as [1, 0, 0, 0]. After 2 it is [1, 0, 1, 0]. After 3 it is [1, 0, 1, 1]. After 1 it is [1, 1, 1, 2]. The answer is the last entry, 2: the choices {3} and {2, 1}.

Time is O(n · total) and space is O(total), since the table runs from 0 to P.
