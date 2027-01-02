## Check each number against the others

Two numbers need one comparison. With three, the winner of that comparison may still lose to the number you haven't looked at.

Start from what "largest" means: no other number beats it. So take each number in turn and compare it with the other two. If one of them is larger, this number is out. If neither is larger, this number is the answer.

The picture below walks the first example, one number at a time. Each row of the grid is one number being checked. A red cell means it met a larger number, and one red cell is enough to rule it out.

<figure data-figure="each-checked"></figure>

Only 7 gets through its row without a red cell, so the answer is 7.

Ask whether another number is **larger**, not whether this one is larger than both. In the third example, 5, 8 and 8, neither 8 is larger than the other. Both pass the check, and both give the same answer.

This is correct, but it repeats itself. It compares 3 with 7 in the first row, and 7 with 3 again in the second. Three numbers with two comparisons each can take six. The time is still O(1), because there are always three numbers. The space is O(1) too.

## Compare as you go

Once a number has lost, it can't be the largest. So we can forget it and keep only the winner.

Keep one value, the best so far. Start it at the first number. Then compare each of the other two with the best, and replace the best when the new number is larger.

The picture below runs this on the same example. Watch the blue line, which marks the best so far. It can only rise.

<figure data-figure="carry-best"></figure>

Notice the comparison that never happens: 5 is not compared with 3. The best, 7, had already beaten 3, and 5 lost to 7.

### Why nothing is missed

After each step, the best is at least as large as every number read so far. It is also one of those numbers. After the third number, that makes it the largest of all three. A tie changes nothing, because replacing 8 with another 8 leaves the same value.

### Two ways to get it wrong

**Starting the best at zero.** Zero may not be one of the three numbers. On -1, -2 and -3, nothing beats zero, so the code returns 0. The answer is -1. Start from a real number instead.

**Leaving out the third number.** On 1, 2 and 9, comparing only the first two returns 2. The answer is 9.

### Cost

There are always two comparisons, one for each number after the first. That is O(1) time. We keep three numbers and one best value, so the space is O(1) as well.

Two is also the fewest that can work. Every number except the answer has to lose at least once, and each comparison has one loser.

The same loop finds the largest of any longer list. This pattern is called a running maximum. For `n` numbers it takes `n - 1` comparisons, which is O(n) time.
