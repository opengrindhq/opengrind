## Try every split

Two things are open at once: which range to pick, and which number to take at each index in it. A split that is uneven now can still become good one index later.

One number tells us how a split stands: the sum taken from `nums1` minus the sum taken from `nums2`. Call it the difference. Taking `nums1[i]` adds to it. Taking `nums2[i]` takes away from it. A split is good exactly when its difference is 0.

So start at each index in turn, and try both numbers at every index after it. Each time the difference is 0, count one. The empty range also has difference 0, but it is not a range, so the check comes only after a number is taken.

The picture below does this for the fourth example, `nums1 = [1, 2, 1]` and `nums2 = [2, 1, 1]`. Each step counts the zeros from one start.

<figure data-figure="every-split"></figure>

It is correct, because every split has its own box. But each extra index doubles the splits. With 200 indices that is O(2^n) time, which can never finish. The space is O(n), for a recursion up to `n` calls deep.

The last step shows the waste. Two splits stand at 0 after the same index. The branches under them are the same, and we draw both.

## Count splits by their difference

Take two splits that end at the same index with the same difference. Whatever number comes next changes both by the same amount. So they will always be good together or not good together. We don't need to know which numbers they took, only how many such splits there are.

So keep one box for each difference. It holds how many splits ending at the current index have that difference. For the next index, build a new row of boxes:

- A new range starts here. It puts one split in box `nums1[i]` and one in box `-nums2[i]`.
- Every old count goes on both ways: to the box `nums1[i]` higher, and to the box `nums2[i]` lower.

Then add the count in box 0 to the answer.

Step through the picture. Watch box 0 at index 1: two different splits land in it. At index 2 they move on together, in one step.

<figure data-figure="by-difference"></figure>

This is dynamic programming: each row of counts is built from the row before. In code, a hash map holds the boxes, so negative differences need no special care.

### Why nothing is missed or counted twice

Every range ends at exactly one index. Its last number was taken either alone, as a new range, or on top of a split that ended one index earlier. Each case is added once. So every split sits in one box at the index where it ends, and it is counted there if that box is 0.

### Count splits, not indices

Add the whole count in box 0, not 1 for the index. On `nums1 = [2, 2]` and `nums2 = [2, 2]`, two good splits end at index 1. Adding 1 per index answers 1, and the right answer is 2.

Zeros follow the same rule. In the third example, `[0]` and `[0]`, both numbers put a split in box 0. Those are two different splits, so the answer is 2.

### Cost

Every number is at most 9. So with `n` indices the difference stays between `-9n` and `9n`, which is at most `18n + 1` boxes. Each index visits each box once, so the time is O(n²). For 200 indices that is well under a million moves. Two rows of boxes take O(n) space.

The counts themselves grow very large, so take the remainder by `10^9 + 7` at every addition.
