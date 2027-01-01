## Split the digits into two groups

Two sums are mixed together in one string. The digits of the even total and the odd total take turns, so neither sum sits in one place.

The direct way is to separate them. Read the string once. Put each digit from an even position in one list, and each digit from an odd position in another. Then add up both lists and compare.

The picture below does this for the fourth example, `36421`. Watch the position, not the digit. The 6 is an even number, but it sits at position 1, so it joins the odd group.

<figure data-figure="split"></figure>

This is correct because every digit lands in exactly one group, and the two totals are the ones the question asks about.

For `n` digits it takes O(n) time. It also copies every digit into a list, so it uses O(n) space. But a digit is no longer needed once it has been added to its total. And the question never asks what the totals are, only whether they match.

## Track the difference between the two totals

Two totals are equal exactly when their difference is zero. So we can keep that one number: the even total minus the odd total.

It starts at 0. A digit at an even position makes the even total bigger, so add it. A digit at an odd position makes the odd total bigger, so take it away. After the last digit, check whether the difference is 0.

The picture below walks the same example along a line of numbers. Above zero, the even total is ahead. Below zero, the odd total is ahead.

<figure data-figure="one-number"></figure>

Now the same walk on the second example, `90`. Its difference never comes back to zero.

<figure data-figure="ends-ahead"></figure>

### Why it's correct

After each step, the number is the even total so far minus the odd total so far. Each digit changes one of those totals, and it changes the difference by the same amount. So at the end, zero means equal totals, and any other number means one side is ahead.

Only the last value counts. The difference can pass through zero in the middle and move away again.

### Digits are characters

Each item of the string is a character, not a number. In C++ and Java, `num[i]` or `num.charAt(i)` used as a number gives its character code, and the code of `'0'` is 48. Subtract `'0'` to get the digit.

Forgetting this is easy to miss. With an even length, both sides get the same number of extra 48s, and they cancel. With an odd length, the even side gets one more. On `36421` that mistake returns `false`, but the answer is `true`.

### Cost

Each digit is read once, with constant work, so this is O(n) time. It stores one number however long the string is, so it is O(1) space. With 100 digits the difference stays between -450 and 450, so a normal integer is plenty.
