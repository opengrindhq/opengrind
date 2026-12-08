## Try every next pair, backing up when stuck

Build the line one pair at a time. At each step, try every unused pair that starts where the line currently ends. If the line can't be completed from there, take that pair back out and try the next one. This always finds a valid line, but a bad early choice can cost a lot of backtracking. In the worst case it tries nearly every order of the pairs: exponential time, O(E) space for the line.

## Walk until stuck, then splice in the loops

Count, for each number, how many pairs leave it and how many arrive. The line must start at a number with one more leaving than arriving. If there is none, the pairs form a loop and any number works.

From the start, walk along unused pairs until you reach a number with nothing left to leave by. That number must be the end of the line, but some pairs may still be unused. Back up one step at a time. At each number you pass, if it still has an unused pair leaving it, walk a loop from there and add it in. When you back up past a number with nothing left, write it down. Reverse the written list to get the line.

Walk through `pairs = [[6, 2], [1, 6], [2, 1], [2, 9]]`. Number 2 has two pairs leaving and one arriving, so the walk starts there. Taking 2 to 9 first reaches 9, which has nothing leaving it, so 9 is written down. Back at 2, the pair 2 to 1 is still unused, and the loop 2 to 1, 1 to 6, 6 to 2 closes back to 2. Writing the numbers down as they finish gives 9, 2, 6, 1, 2. Reversed, that is 2, 1, 6, 2, 9, which is the line `[[2, 1], [1, 6], [6, 2], [2, 9]]`.

Each pair is walked once and each number is written once. This takes O(n) time and O(n) space, where n is the number of pairs.
