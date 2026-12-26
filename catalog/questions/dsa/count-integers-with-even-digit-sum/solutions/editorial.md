## Test every number

Looking at the last digit tells you whether a number is even. It doesn't tell you whether its digit sum is even, because every digit has a say in that.

It is tempting to mix the two up and count the even numbers. The picture below runs that idea on `num = 10`. Watch what happens at the first number with two digits.

<figure data-figure="even-number"></figure>

Up to 9 the idea works, because a single digit is its own digit sum. Then 10 breaks it. It is an even number, but 1 + 0 is 1, which is odd. The code returns 5, and the answer is 4.

So we work with the digits. For each number from 1 to `num`, add up its digits and check whether the sum is even. If it is, add one to the count.

To add up the digits, take the remainder after dividing by 10. That is the last digit. Then divide by 10 and drop the remainder, which takes that digit off. Repeat until 0 is left. For 101, the digits come off as 1, 0 and 1, so the sum is 2. The zero in the middle adds nothing, and the number still counts.

The picture below does this for the first example, `num = 12`. Watch 10 and 11: the even number is skipped, and the odd one counts.

<figure data-figure="check-each"></figure>

The numbers that count are 2, 4, 6, 8 and 11, so the answer is 5.

### Why it's correct

Every number in the range is checked exactly once, by the rule in the question. Nothing is guessed or skipped, so nothing can be missed.

Two slips are common:

- **Stopping one short.** The range includes `num` itself. A loop that ends before it returns 0 on `num = 2`, but the answer is 1. All three examples hide this slip, because their last number doesn't count anyway.
- **Keeping the old digit sum.** The sum must start again at 0 for each number. Without that, `num = 12` gives 6 instead of 5.

### Cost

There are `num` numbers, and adding up one number's digits takes one step per digit. The number of digits grows like log `num`, so the time is O(num · log num). Here that is at most 1000 numbers with at most four digits each, which is very little work. We keep only a few variables, so the extra space is O(1).

This is the brute force, and we stop here because the limit is so small. A shortcut does exist. Pair each even number with the odd number after it: 10 with 11, or 12 with 13. Only the last digit differs, and it differs by one. So exactly one number in each pair has an even digit sum. For a much larger `num` you could count pairs instead of numbers.
