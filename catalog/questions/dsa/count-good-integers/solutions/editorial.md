## List every order of every palindrome

A number is good because of a different number, its reordering. So testing numbers one at a time is hard work: a ten-digit number can have millions of orders to try.

Turn it around and start from the palindromes. A palindrome is fixed by its first half, because the second half is its mirror. For `n = 4`, the half `18` can only become `1881`. So we run through the halves, build each palindrome, and keep the ones divisible by `k`.

Every reordering of a kept palindrome is a good number, unless it starts with 0. Write them all down in a set, which drops repeats.

The picture below does this for `n = 4` and `k = 9`. Watch the rows that add nothing.

<figure data-figure="every-order"></figure>

The answer is 28. Four of the ten rows were wasted, because `1881` and `8118` have the same digits and so the same orders.

It misses nothing. A good number can be reordered into some palindrome we kept, so it appears in that palindrome's row.

### Cost

There are at most 9 × 10^(half − 1) palindromes, where `half` is `n / 2` rounded up. Each can have a huge number of orders, up to `n!` as a loose limit. That gives O(10^(n/2) × n × n!) time. The set can hold a large share of all `n`-digit numbers, so space is O(n × 10^n). For `n = 10` and `k = 1`, that is almost 4 billion orders to write, and more than 41 million numbers in the set.

## Count the orders of each digit set once

We don't need the numbers, only how many there are. Two facts save the work.

**Only the digits matter.** Whether a number is good depends on which digits it has, not their order. So sort each palindrome's digits to get its digit set, such as `1188`. If the set was seen before, skip it.

**Orders can be counted without listing them.** Take the digits 0, 0, 9, 9. Four different digits would have 4 × 3 × 2 × 1 = 24 orders, which is written 4! and called 4 factorial. But the two 0s can trade places and the number looks the same, so 24 counts everything twice. The two 9s do the same. That leaves 24 ÷ 2 ÷ 2 = 6 orders.

In general, take the factorial of the number of digits. Then divide by the factorial of how often each digit appears.

Some of those orders start with 0. Fix one 0 in front, and the other digits 0, 9, 9 can take any order: 6 ÷ 2 = 3 ways. So this set makes 6 − 3 = 3 numbers.

The picture below runs the same example. The grid holds every first half, so the cell `18` stands for `1881`. The top row is faded because a first half can't start with 0. Of the other 90 halves, only 10 make a palindrome divisible by 9.

<figure data-figure="digit-sets"></figure>

The ten palindromes share six digit sets. Each set adds its numbers once, and nothing is listed.

### Why no number is counted twice

Every number has exactly one digit set, so it can only be counted with that set. We add each set once. And every number in a set that doesn't start with 0 is good, because the set came from a palindrome divisible by `k`.

Two slips break this. For `n = 4` and `k = 9`, adding once per palindrome counts the orders of `1881` again at `8118`, and returns 52. For `n = 3` and `k = 1`, keeping the orders that start with 0 counts `011`, which has only two digits.

### Cost

For `n = 10` there are 90,000 first halves to try. Each one builds a palindrome and sorts its `n` digits, so this is O(10^(n/2) × n log n) time. The kept palindromes and the digit sets take O(10^(n/2) × n) space.
