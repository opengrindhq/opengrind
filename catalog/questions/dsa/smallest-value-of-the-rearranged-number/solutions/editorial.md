## Sort the digits and fix the front

We can use any order of the digits, and there are a lot of orders. A number with 16 digits has up to 16! of them, about 21 trillion. Trying them all is correct, but far too slow.

We don't need to try them, because the places are not equal. In `42010`, the 4 is worth 40,000 and the 1 is worth 10. The front place always weighs the most.

So take any two digits with the larger one further left. Swap them, and the value drops. The smallest order has no such pair left, so its digits run from smallest to largest.

### Settle the front

One rule gets in the way: the result can't start with a zero. For `42010`, smallest to largest is `00124`, which isn't allowed.

The front needs a digit that isn't zero, and the smallest such digit costs the least. In the sorted digits, it is the first one after the zeros. We move it to the front and leave the rest alone.

The picture below does this. Watch the search pass the zeros and stop at the first digit that may lead.

<figure data-figure="front-digit"></figure>

### Check the sum

Now add the new order up, place by place. The picture below goes from the heaviest place to the lightest. At each step, compare the digit with the ones to its right: after the front, none of them is smaller.

<figure data-figure="above-zero"></figure>

A larger digit in the front place would cost at least 10,000 more. The four places after it add up to less than 10,000, so they could never win that back. The same holds at every later place.

### Below zero, turn it round

A negative number is smaller when it is further below zero. So its size, the number without the minus, should be as big as possible.

The picture below shows what goes wrong if we keep the positive rule for `-4061`. It finds the smallest size, which gives the largest value.

<figure data-figure="wrong-below-zero"></figure>

For the biggest size, the large digits go in the heavy places. That is the sorted order read backwards. The front is safe too: the largest digit is zero only when `num` itself is zero.

<figure data-figure="below-zero"></figure>

### Edge cases

- `0` has no digit that may lead, so the search would run off the end. Return `0` before sorting.
- Take the digits from the size, not from `num` as written. Otherwise the minus sign gets sorted along with them.

### Cost

For `d` digits, sorting takes O(d log d) time. Finding the front digit and adding up the places take one pass each. The digits are kept in a string, so the space is O(d). Here `d` is at most 16.

This is a greedy choice: fill the heaviest place with the best digit allowed, then move to the next. It works because a heavier place always outweighs all the lighter ones together.
