## Try every rearrangement

Moving one digit can change a number by a little or by a lot. So it is hard to see at a glance which rearrangement comes right after `n`.

We can always find it by checking. Make every number the digits can form, keep only those larger than `n`, and take the smallest. The picture below does this for 132. Watch the line: the answer is the lowest column above it.

<figure data-figure="every-number"></figure>

If nothing is above the line, or the best number is too big for 32 bits, return `-1`.

It is correct, because nothing is skipped. But d digits have d factorial arrangements. At ten digits that is 3,628,800. Each takes about d steps to make, so the time is O(d × d!). The code keeps every number in a list, so the space is O(d!).

## Find the pivot, swap, reverse the tail

Two rearrangements of the same digits are compared from the left, and the first place that differs decides. So the smallest step up keeps the front of `n` and changes it as far to the right as it can.

Read the digits from the right. While they never rise from left to right, that tail is in its largest order. No change inside it can make the number larger. The first digit smaller than the one after it can be raised. That digit is often called the pivot.

Three choices then give the answer:

1. Raise the rightmost digit that can be raised.
2. Raise it by as little as possible, to the smallest larger digit in the tail.
3. Put the rest of the tail in its smallest order.

The picture below does this for 13542. Watch the grey tail: it only falls, and that answers the first two choices.

<figure data-figure="raise-one"></figure>

This is the next permutation method, used on the digits of a number.

### Why reversing is enough

The tail never rises before the swap. We swap in the rightmost digit larger than the pivot. Everything before it in the tail is at least as large, and everything after it is no larger than the pivot. So the old pivot fits exactly there, and the tail still never rises. Reversing it gives its smallest order.

Two slips break this. The first larger digit from the left of the tail is the largest one, not the smallest. On 132 it raises the 1 to 3 and gives 321, but the answer is 213.

The other slip is taking the wrong copy of a repeated digit. On 24331, swapping the 2 with the left 3 leaves the tail 4, 2, 3, 1. It no longer falls, so reversing it doesn't sort it. Walking `j` from the right end finds the right copy.

### When there is no larger number

If the digits never rise, no digit can be raised, and `n` is already the largest. Equal neighbours count as not rising.

<figure data-figure="none-to-raise"></figure>

### When the answer is too big

A larger rearrangement can exist and still not fit. The largest signed 32-bit integer is 2,147,483,647, which also has ten digits. So build the result in a wider type, such as a 64-bit integer, and compare before returning.

<figure data-figure="too-big"></figure>

### Cost

Finding `i`, finding `j`, reversing the tail and reading the number each go over the digits at most once. That is O(d) time for d digits. The digits are copied into a list, so the space is O(d). As `n` has at most ten digits, both are tiny.
