## Try every subset

A list of 12 numbers has 4,096 subsets, and each one has its own XOR total. We need the sum of all of them.

The simplest way is to build each subset. A bit mask, a number whose binary digits are used as switches, keeps track of them. Bit `i` of `mask` says whether `nums[i]` is chosen. As `mask` counts from 0 to `2ⁿ - 1`, it goes through every subset once.

For each mask, XOR the chosen numbers into `chosen_xor`, then add it to `total`. The picture below runs this on the fourth example, `nums = [5, 1, 12]`. Each row of the table is one subset, and orange marks the 1s in its XOR total.

<figure data-figure="every-subset"></figure>

It is correct, because every subset gets one row. Combine with XOR, not OR. On `or-not-xor-trap`, `nums = [3, 1]`, OR gives 7 and the answer is 6. Both numbers have a 1 in the ones place, and XOR cancels the two.

There are 2ⁿ subsets, and each takes `n` steps. That is O(2ⁿ × n) time and O(1) space. It is fast enough for 12 numbers, but each extra number doubles the work.

## Count each bit across the subsets

We added that table row by row. We can also add it column by column. A column is one binary place, and each 1 in it is worth that place's value. So we only need to know how many 1s each column holds.

If no number has a 1 in a place, the column is all zeros. Otherwise, pick one number that has a 1 there. In the fours place of our example, 5 is such a number.

Pair every subset without 5 with the same subset plus 5. Adding 5 XORs a 1 into the fours place, so that digit flips. The picture below puts each pair side by side.

<figure data-figure="pair-up"></figure>

Each pair has exactly one 1 in that place. So the column has a 1 in half of its rows, which is 2ⁿ⁻¹ of them. The other numbers can't change that count.

Now we only need the places that appear in some number. The OR of the whole list has a 1 in exactly those places. The answer is that OR times 2ⁿ⁻¹.

The picture below runs this on the same example. Watch the orange columns: 1 adds no new place, and the twos place is never lit.

<figure data-figure="columns"></figure>

### Why it is correct

Every 1 in the table is counted once, in its own column. A column whose place is in `combined` has `half` 1s, by the pairing. A column whose place isn't there has none. So the sum is `combined × half`.

### The traps

Adding the numbers instead of using OR counts a shared place twice. On `two-equal`, `nums = [4, 4]`, that gives 16, but the answer is 8. The column still has only two 1s.

Multiplying by 2ⁿ counts every row, not half of them. On the second example, `nums = [7]`, that gives 14. The two subsets have totals 0 and 7, so the answer is 7.

### Cost

One pass over the list, with one OR for each number, is O(n) time. We keep two integers, so it is O(1) space.
