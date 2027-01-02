## Count up in steps of the digit sum

There are two small jobs here. A number doesn't hand over its digits, so we have to get them out. Then we have to tell whether `x` divides evenly by their sum.

Start with the digits. Divide a number by 10, and what is left over is its last digit. The result of the division is the number without that digit. So take the last digit, add it to a sum, and go on until nothing is left.

The picture below does this for the third example, `x = 14`.

<figure data-figure="add-up"></figure>

Now the second job. Dividing evenly by 5 means being made of whole fives. So count up in fives: 5, 10, 15. If the count lands on `x`, it divides evenly. If it jumps over `x`, it does not.

Watch the end of the last row in the picture below.

<figure data-figure="step-past"></figure>

In the first example, `x = 81` and its digits add up to 9. This time the last row is full.

<figure data-figure="step-onto"></figure>

This is correct, because the count lands on every multiple of the digit sum and on nothing else.

### Cost

The count takes `x` divided by the digit sum steps. That is largest when the digit sum is 1: for `x = 100` it takes 100 steps. So this is O(x) time and O(1) space. It is fast enough for these limits, but a large `x` would need millions of steps for a yes or no.

## Add the digits, then divide once

Look at the rows again. The full rows never decide anything. **Only the last row matters: is anything left over after the full ones?**

One division answers that. The picture below uses `x = 14` again. It crosses out all the full rows at once and looks at what remains.

<figure data-figure="one-division"></figure>

What a division leaves over is called the remainder, and the `%` operator gives it. So after adding the digits, work out `x % digit_sum`. If it is 0, return the digit sum. If not, return -1.

The last picture runs the whole solution on `x = 100`, the largest input. Watch the two zeros: they add nothing, but they have to come off before the 1 can be reached.

<figure data-figure="three-digits"></figure>

### Why it's correct

The loop takes off one digit at a time and stops when none is left, so each digit is added exactly once. It works for any number of digits.

Adding just the tens and the ones is the near miss. In code that is `x // 10 + x % 10`. On `x = 100` it adds 10 and 0, and returns 10 instead of 1.

The division is always safe. `x` is at least 1, so it has a digit above 0, and the digit sum is never 0.

Keep `x` itself for the division. The loop needs a copy to cut down, called `rest` in the code. After the loop that copy is 0, and 0 divides evenly by everything.

### Cost

The loop runs once for each digit, and a number `x` has about log `x` digits. The division is one more step. So this is O(log x) time. It keeps only a few numbers, so it is O(1) space.
