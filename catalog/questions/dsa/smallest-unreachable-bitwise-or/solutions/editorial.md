## Test every target in turn

There are too many groups to try. A list of `n` elements has `2^n - 1` of them, and many make the same number.

So start from the other side. Take one target, such as 6, and ask which elements could be in its group. OR never removes a 1. An element with a 1 where the target has a 0 would spoil the result, so leave it out. Every other element fits inside the target and can only help.

That gives a simple test. OR together every element that fits. If the result is the target, some group makes it. If not, no group does.

The picture below tests 1, 2, 3 and so on, on `nums = [12, 1, 4, 3, 2]`. Watch how many elements fit inside each target.

<figure data-figure="each-target"></figure>

The first target that fails is the answer, 8. Each target reads the whole list, so the time is O(n × answer). The elements that fit are kept in a list, so the space is O(n).

The answer can be as large as 2^30, about a billion. With 100,000 elements, that is far too slow.

## Check the powers of two in order

Look again at the targets 1, 2, 4 and 8. Each is a power of two, so it has a single 1 in binary. Any other element with that 1 has a second 1 somewhere, which spoils the OR. **Only an element equal to a power of two can make it.**

The other targets need no test. 7 is 4 OR 2 OR 1, and each of those is smaller than 7. Every number is the OR of powers of two like this. If all the powers up to a number are in the list, some group makes it.

So look only for 1, 2, 4, 8 and so on. Put the elements in a hash set, which answers "is this value here?" in one step on average. Return the first power that is missing.

The picture below runs this on the same list. Each power it finds turns more numbers green. The last one is missing.

<figure data-figure="powers"></figure>

Four lookups replace the eight targets tested before.

### Why it's correct

Call the first missing power `p`. No group makes `p`, because only an element equal to `p` could. Every smaller number uses only powers below `p`, and those are all in the list. So every smaller number can be made, and `p` is the smallest that can't.

### The trap

It is tempting to return the smallest number that isn't in the list. The picture below runs that idea on `nums = [1, 2, 8, 16]`.

<figure data-figure="missing-value"></figure>

3 is missing from the list, but 1 and 2 make it. A missing number only matters when it is a power of two.

### Cost

Building the set takes O(n) time. Elements are at most 10^9, and 2^30 is larger than that, so at most 31 powers are looked up. The total is O(n) time. The set takes O(n) space.

The largest possible answer is 2^30, which fits in a 32-bit integer.
