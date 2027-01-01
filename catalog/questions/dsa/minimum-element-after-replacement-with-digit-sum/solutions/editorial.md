## Write out the new list

The smallest number in the list may not have the smallest new value. In `nums = [38, 205, 9, 40]`, the smallest number is 9. But 40 becomes 4, which is lower. So we have to replace every number before we can compare.

The simplest way does what the question says. Write a number as text, and its digits are already side by side. Turn each character back into a digit and add them up. Put the total in a new list. When the list is full, return its smallest value.

The picture below builds the new list for `nums = [38, 205, 9, 40]`, one number at a time. Watch the largest number, 205: its new value is lower than that of 38 or 9.

<figure data-figure="new-list"></figure>

It is correct, because every number is replaced and every new value is compared. Call the count of numbers `n`, and the most digits in any number `d`. Each digit is added once, so the time is O(n × d).

The memory is the weak spot. We store all `n` new values and look at each one only once more. The text of one number takes up to `d` characters as well, so the space is O(n + d).

## Keep only the smallest

We can do without the text and without the list.

### Cut off the last digit

Divide 205 by 10. The result is 20, and the remainder is 5. The remainder is the last digit, and the 20 holds every digit before it. Divide 20 the same way, and go on until nothing is left. Each digit comes off exactly once.

The picture below does this for all four numbers. Watch the second step of 205: the digit cut off is 0, but 2 is still left.

<figure data-figure="cut-digits"></figure>

The loop has to stop when nothing is left, not when a digit is 0. On `nums = [1000, 5000]`, stopping at the first 0 gives 0 for both numbers. The answer is 1.

### Remember one value

Suppose one new value is 11 and the next is 7. The 11 can never be the answer now, whatever comes later. So there is no reason to store it.

That holds at every step. Compare each new value with the smallest so far, and keep the lower one. This is called a running minimum. The picture below crosses out the loser of each comparison.

<figure data-figure="running-best"></figure>

### Why it's correct

A new value is dropped only when another one is at least as small. So the smallest value is never lost, and it is what we hold at the end. If two new values are equal, keeping either one gives the same answer.

The tempting shortcut is to pick the smallest number first and replace only that. On `nums = [5, 10, 15, 20]` it returns 5, but 10 becomes 1.

### Cost

Every digit is still added once, so the time is O(n × d). No number here has more than 5 digits, so that is at most 500 divisions. We keep only the smallest so far, the total, and what is left of one number. That is O(1) space.
