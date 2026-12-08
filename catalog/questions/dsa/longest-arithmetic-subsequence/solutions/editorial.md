## Walk forward from every starting pair

Take each pair of positions as the first two numbers of a run. Their difference fixes the step. Walk forward from the second number and take each later number that equals the value the run needs next. Keep the longest run seen.

This is correct, because for a fixed pair, taking the first match at each step never loses a longer run. But there are about n²/2 pairs and each walk scans up to n numbers. That is O(n³) time and O(1) space. At 1000 numbers it does far too much work.

## Best run per position, keyed by step

Go through the numbers left to right. For each position j, look at every earlier position i. The step from i to j is `nums[j] - nums[i]`. If a run already ends at i with that step, this run grows by one. If not, the pair (i, j) is a run of length 2.

Keep, for position j, the longest run for each step. Then the answer is the largest value stored anywhere.

On the example `[2, 5, 6, 9, 12]`, the position of 9 gets a run of length 2 with step 3 from 6, and the position of 12 looks back at 9. The entry for step 3 at 9 is 2, so 12 gets 3. The answer is 3.

This is O(n²) time. The table for each position holds at most one entry per earlier position, so the space is O(n²) in the worst case.
