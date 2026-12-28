## Check every subarray

A longer subarray has an easier test, because each value is multiplied by a bigger length. But a longer subarray can also take in a smaller value, which makes the test harder. So neither the longest nor the shortest is a safe guess.

The start is simple. Every element must pass, so only the smallest one matters. A subarray is good when `smallest * size > threshold`.

Take each start in turn and add one element at a time, keeping the smallest value seen. The picture below does this on the fourth example. The product is a block of squares: as high as the smallest value, as long as the subarray. Each step fills one row of the grid of subarrays.

<figure data-figure="every-window"></figure>

This is correct, because no subarray is skipped. But 100,000 elements have about 5 billion subarrays. That is O(n²) time and O(1) space, which is too slow.

## Test the widest subarray for each smallest value

Turn it around. Pick one element and let it be the smallest of its subarray. The product is now that value times the length, so longer is always better. **Each element needs one test: the widest subarray in which it is the smallest.**

That subarray reaches out from the element until a smaller value blocks it, and it must reach both ways. The picture below shows what goes wrong when it only reaches left.

<figure data-figure="one-sided"></figure>

### Why one test each is enough

The next picture reaches both ways, beside the same grid of subarrays. Watch the crosses. Each test settles every shorter subarray with the same smallest value: if the widest one fails, they fail too.

<figure data-figure="settled"></figure>

Every subarray has a smallest value, so some element's test covers it. If all the tests fail, nothing is good and the answer is -1.

### Finding where each subarray stops

We still need the two stops of every element. Walking out from each one would cost O(n²) again on a row that only rises, or one where every value is equal.

One pass is enough. Keep a stack of the positions whose right stop hasn't come yet. When a new value arrives, every value on top that is not smaller has met its right stop, so it leaves. What remains under the new value is its nearest smaller value on the left.

<figure data-figure="stops"></figure>

The values on the stack always rise from bottom to top, so this is called a monotonic stack.

Equal values need care. The left stop is a smaller value, but the right stop may be an equal one. So the last of a run of equals gets the full width. If equals stopped both sides, `nums = [2, 2, 2]` with threshold 5 would test three subarrays of length 1 and return -1. The answer is 3.

The product can reach 10⁹ × 10⁵, so C++ and Java need a 64-bit integer for it.

### Cost

Each position goes on the stack once and leaves at most once. The tests are one more pass. So this is O(n) time, and O(n) space for the stack and the two lists of stops.
