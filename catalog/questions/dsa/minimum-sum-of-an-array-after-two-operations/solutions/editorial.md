## Try every way to use the moves

A move that saves the most on one value may be worth more on another. The two limits are shared by the whole list, so every move you spend is one the other values can't have.

Take 9 and 5, with `k = 6` and one of each move. Halving the largest value first turns the 9 into 5. Now nothing reaches 6, so the subtraction is wasted and the sum is 10. Putting both moves on the 9 gives 2 + 5 = 7. The best is 6: subtract from the 9 and halve the 5.

So start with one value alone. It can be left, halved, lowered by `k`, or both. For both, the order matters. The picture below works out each value of the second example, where `k` is 2.

<figure data-figure="one-value"></figure>

Halving first never ends higher, because the subtraction then takes off all of `k`. But it isn't always allowed. With 9 and 5, where `k` is 6, halving the 9 first leaves 5, which is below 6. Then the only order is to subtract first, for 3 and then 2. So the code keeps the smaller of the orders that are allowed.

Each value now has at most four options. Try each option for the first value, and with it every option for the next. The picture below lists every way for 9 and 5. Look at the orange rows at the end.

<figure data-figure="every-way"></figure>

No way is skipped, so the smallest sum is right. But each value can multiply the number of ways by four. That is O(n · 4^n) time, counting the additions for each sum, and O(n) space. With 100 values it never finishes.

## Table over the counts of each operation

The orange rows show what to throw away. Two ways that used the same number of halvings and subtractions have the same moves left. Whatever later values do after one, they can do after the other. So only the smaller sum matters.

Keep one number for each pair of counts. `best[a][b]` is the smallest sum so far that used `a` halvings and `b` subtractions. Then take the values one at a time. From each box reached so far, try every option of the value that still fits both limits. Each new sum goes to the box for its new counts, and a box keeps the smallest sum it is sent.

In the picture below, the left grid holds the sums before a value and the right grid the sums with it. Orange is the box being read, blue is the option tried, and purple is the box it reaches. Watch box 1, 0 near the end, when 10 replaces 12.

<figure data-figure="table"></figure>

This is dynamic programming: each answer is built from smaller saved ones. It is a knapsack with two limits, where each value picks one of its options.

### Why it's correct

Before any value, only box 0, 0 is reached, with sum 0. Each value must end as one of its options, and every option that fits is tried from every box. A sum that gets dropped had a smaller one with the same counts, so it could never win. After the last value, the grid holds the smallest sum for every pair of counts.

The new grid must start empty. Suppose the sums were written over the old grid instead. An old sum doesn't include this value yet, so it is often smaller and stays. The value is then skipped for free. On 9 and 5, box 0, 0 would keep its 0, and the code would return 0.

The answer is the smallest number in the whole grid, not the one in the last corner. With `nums = [1, 2, 3]` and `k = 10`, no value can be subtracted from. The corner for three subtractions is never reached, but three halvings give a sum of 4.

### Cost

For each value, the code visits at most (op1 + 1) · (op2 + 1) boxes and tries at most four options in each. That is O(n · op1 · op2) time, a few million steps at the limits. Only two grids are kept, so the space is O(op1 · op2).
