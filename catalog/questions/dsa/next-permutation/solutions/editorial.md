## Try every arrangement

Two arrangements are compared like words in a dictionary. That makes "the next one" easy to define and hard to see. It may move one value or all of them.

We can always find it by checking. Make every arrangement, keep only those larger than the list, and take the smallest of these. If none is larger, the answer is the values in sorted order. The picture below does this on the first example.

<figure data-figure="every-arrangement"></figure>

It is correct, because nothing is skipped. But n different values have n factorial arrangements: over three million for 10 values. Each one takes about n steps to make and compare, so the time is O(n × n!). The code below keeps them all in a list, so the space is O(n × n!) too.

## Sort the tail

The first place that differs decides which arrangement is larger. So the smallest step up leaves the front alone and changes the list as far to the right as it can.

Read the list from the right. As long as the values never rise from left to right, that tail is in its largest order. No change inside it can make the list larger. The first value that is smaller than the one after it can be raised. This place is often called the pivot.

Three choices then give the next arrangement:

1. Raise the rightmost value that can be raised.
2. Raise it by as little as possible, to the smallest larger value in the tail.
3. Put the rest of the tail in its smallest order.

The picture below does this on `nums = [2, 3, 6, 5, 4, 1]`. Watch the grey tail: it only falls, and that is what answers the first two choices.

<figure data-figure="raise-one"></figure>

Taking the first larger value from the left of the tail is a common slip. The tail falls, so that value is the largest one, not the smallest. On `nums = [1, 2, 4, 3]` it raises the 2 to 4, but the answer raises it to 3.

The two walks are O(n) and the sort is O(n log n), so the time is O(n log n). A library sort may also use memory of its own, up to O(n). The question allows only a fixed amount.

## Swap once, reverse the tail

The sort does more work than we need, because the tail already has an order.

It never rises before the swap. The value swapped in is the rightmost one larger than the pivot. So everything before it in the tail is at least as large, and everything after it is no larger than the pivot. The old pivot fits exactly there, and the tail still never rises. Reversing it gives its smallest order.

The picture below starts once `i` and `j` are found. Watch the bracket under the tail.

<figure data-figure="turn-round"></figure>

### When there is no larger arrangement

If the list never rises, no value can be raised. It is already the largest arrangement. The tail is then the whole list, and reversing it gives the smallest one. So the same last step covers this case, with no swap before it.

<figure data-figure="wrap-around"></figure>

### Equal values

Both comparisons have to treat equal as not larger. The search for `i` passes over equal neighbours, and the search for `j` passes over values equal to the pivot.

When the smallest larger value appears twice, take the rightmost copy. On `nums = [2, 4, 3, 3, 1]`, swapping with the left 3 leaves the tail 4, 2, 3, 1. That tail no longer falls, so reversing it doesn't sort it. Walking `j` from the right end finds the right copy without any extra check.

### Cost

Finding `i`, finding `j` and reversing the tail each go over the list at most once. That is O(n) time. Only a few positions are stored, so the extra space is O(1).
