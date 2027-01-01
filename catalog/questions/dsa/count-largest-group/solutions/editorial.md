## Count one group at a time

The question asks for two things in a row. First we need the size of every group. Only then can we see how many groups share the largest size.

A group is named by its digit sum. To find the size of group 1, add up the digits of every number from 1 to `n` and count the ones that come to 1. Then do the same for group 2, and so on. Once every number has a group, we can stop, because any higher group is empty.

The picture below does this for `n = 12`. A row is a group and a column is a number. Each step fills one row.

<figure data-figure="one-group"></figure>

No group is skipped, so the sizes are right. But look at any column: the same number is checked in every row. For `n = 10,000` there are 36 groups, so every number's digits are added up 36 times.

The number of groups grows with the number of digits, and so does the work for one digit sum. That makes O(n log² n) time. Listing a group's numbers takes O(n) space.

## Tally each digit sum, then count the biggest tallies

A number's digits have only one sum. So one digit sum already says which group the number joins, and every other group is ruled out.

That lets us turn the work around. Instead of asking each group for its numbers, ask each number for its group. Keep one counter for each digit sum, and add one to the counter the number points to.

Add up the digits by taking the last one with `% 10` and dropping it with a whole division by 10, until nothing is left.

Watch the columns below. Each step settles one whole column with one digit sum, and the size at the end of one row goes up.

<figure data-figure="one-pass"></figure>

Counting how many items fall under each label is called a frequency count. The labels here are small: the highest digit sum up to 10,000 is 36, from 9,999. So an array with the digit sum as the position is enough, and no hash map is needed.

Now read the finished sizes. Find the largest, then count how many groups have it.

<figure data-figure="ties"></figure>

### Why it's correct

Every number from 1 to `n` adds one to exactly one counter. So after the walk, each counter is the true size of its group. The unused counters hold 0. They can't tie for the largest, because the number 1 always puts something in group 1.

The common mistake is in the last step. For `n = 19` there are ten groups, but group 10 holds only the number 19. The other nine hold two numbers each, so the answer is 9, not 10. Returning the largest size, 2, is also wrong.

### Cost

Each of the `n` numbers costs one step for each of its digits, and a number up to `n` has O(log n) digits. That is O(n log n) time, and at most five steps a number here. The counters are a fixed array of 40, so the space is O(1).
