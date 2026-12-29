## Check every pair

The two biggest numbers are easy to find, but they may not be allowed to pair. Only two numbers with the same largest digit can.

So first work out each number's largest digit. Take its last digit with `x % 10`, drop that digit with `x / 10`, and repeat until nothing is left. Keep the biggest digit seen on the way.

Then try every pair of positions. If the two largest digits match, add the numbers and keep the greatest sum. If no pair ever matches, the answer stays `-1`.

The picture below runs this on `nums = [14, 41, 26, 62, 40]`. The grid has a cell for every pair: the row is the earlier number, the column the later one. A pair that isn't allowed is crossed out. A pair that is allowed shows its sum.

<figure data-figure="every-pair"></figure>

Watch 41 and 62. Their sum would be the biggest of all, but 4 and 6 differ, so it never counts.

It is correct, because no pair is skipped. For `n` numbers there are `n × (n - 1) / 2` pairs, so the pairs take O(n²) time. Working out the digits adds O(n × d), where `d` is the number of digits in a value. The stored digits take O(n) space.

With 100 numbers that is 4,950 pairs, which is fast enough here. On a much longer array it would not be. Most of the work goes on pairs that could never win.

## Pair each number with the biggest earlier number that shares its largest digit

Look at the number 40, with 14 and 41 before it. All three have largest digit 4. Adding 40 to 14 is wasted work, because 41 is bigger and gives a greater sum.

So a new number needs only one partner: the biggest earlier number with the same largest digit. There are ten digits, so ten slots can hold every partner we might need.

Go through the array once. For each number:

1. Work out its largest digit.
2. Look in that digit's slot. If a number is there, add the two and keep the sum if it is the greatest so far.
3. Leave the bigger of the two in the slot.

The picture below runs this on the same numbers. Watch the grid: each step settles a whole column, with one sum at most. Then watch slot 4, where 41 takes the place of 14.

<figure data-figure="one-slot-per-digit"></figure>

Every pair took ten steps. Here five steps settle the same ten cells, with three sums.

Putting items that share a property together like this is called grouping. Here the property is the largest digit, and each group keeps only its biggest number.

### Why nothing is missed

Take the best valid pair, and look at the moment its later number is read. The earlier one has the same largest digit, so it has already been offered to that slot. The slot holds that number or a bigger one. So the sum we try is at least as great as the best pair's.

The slot must keep the biggest number, not the latest. In `nums = [700, 7, 5, 1000, 70]`, the 7 comes after 700. If 7 took the slot, 70 would be added to 7, and the answer would be 707 instead of 770.

An empty slot holds 0, and that 0 is not a number from the array. In `nums = [1, 2, 3]` no two numbers can pair. Code that adds 3 to an empty slot's 0 returns 3, but the answer is `-1`.

### Cost

Each number is read once, and its digits are read once. That is O(n × d) time. A value has at most five digits here, so this grows in step with `n`. The ten slots never grow, so the space is O(1).
