## Write the numbers out and count digits

If every number had one digit, position `n` would simply hold `n`. But 10 takes two positions and 100 takes three, so we can't tell at once which number holds a position.

The simplest way is to write the numbers in order and keep count of the digits. When the count reaches `n`, the wanted digit is inside the number we just wrote.

The picture below does this for `n = 15`. Watch how slowly the count grows.

<figure data-figure="one-by-one"></figure>

Twelve steps for position 15 is fine. For the largest `n`, about 2.1 billion, the walk writes more than 250 million numbers. That is O(n) time, and it is too slow. The space is only the text of one number, O(log n).

## Skip whole groups by digit count

The walk is slow because it adds the same amount again and again. Every number from 10 to 99 adds two digits, so we know their total without writing them: 90 × 2 = 180.

So put the numbers with the same digit count in a group. The groups take 9 × 1, 90 × 2, 900 × 3 positions, and so on. While `n` is past the end of a group, subtract the group's positions and move to the next. What is left of `n` counts from the start of the group we stop in.

Inside a group every number has the same length, so it can be written as rows of equal length. Exactly `n - 1` digits come before the one we want. Divide `n - 1` by the digit count. The quotient is how many whole numbers to pass, and the remainder is how many digits to pass in the next one.

The picture below does this for `n = 198`: two jumps, then one division.

<figure data-figure="jump-and-divide"></figure>

The jumps pay off when `n` is large. Position 1,000,000 is inside the number 185,185. The walk writes all of those numbers, and here five jumps and one division find it.

### Why it is correct

We pass a group only when `n` is larger than its size, so the answer is never in it. When `n` equals the size, the answer is the group's last digit, and we stay. That is why the loop stops at `n <= size`, not `n < size`. With `n = 9`, the wrong test jumps past the 9 and leaves position 0.

Two other slips are common:

- **Not subtracting the groups we passed.** For `n = 12` this counts 12 digits from the start of 10. It lands in 15 and returns 5, but the answer is 1.
- **Dividing `n` instead of `n - 1`.** For `n = 11` two digits are left, and `2 ÷ 2` passes the number 10. But the second of those digits is the 0 of 10.

### Cost

Each group takes more than ten times as many positions as the one before. So the number of groups grows with the digits of `n`, which is O(log n) time. The largest `n` falls in the ninth group. The text of one number takes O(log n) space.

That ninth group takes 8.1 billion positions, more than a 32-bit integer can hold. In C++ and Java, keep the group's size in a 64-bit integer.
