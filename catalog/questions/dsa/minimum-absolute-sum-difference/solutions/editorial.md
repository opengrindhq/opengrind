## Try every copy

There are two choices to make: which position to change, and which value to copy into it. Trying each pair and adding up the whole total again would be slow.

But a change touches only one gap. The others stay as they are. So we can add up the gaps once, then ask how much each position could save.

A position's saving is its gap now, minus the smallest gap any copy would leave. The best total is the old total minus the biggest saving.

The picture below does this on the first example. Each row is one position, named by its target, the value of `nums2` there. Each step tries one value of `nums1` in that place.

<figure data-figure="every-copy"></figure>

Each row also tries the value already there, which means no change. So a saving is never below zero, and "at most one change" needs no special case.

This is correct, because no choice is skipped. But 100,000 positions with 100,000 values each make 10 billion gaps to measure. That is O(n²) time and O(1) space, which is too slow.

## Nearest value in a sorted copy

Look at one row of that grid. Only its smallest gap was used, and that belongs to the value of `nums1` closest to the target. We want to find that value without trying the rest.

Put the values of `nums1` in order, in a separate list. A target then falls somewhere among them. One value is just below it, and one is at or just above it. Every other value is behind one of those two, so it is further away. At most two distances settle each position.

The picture below shows this on the fourth example. Watch how many values are crossed out without being measured.

<figure data-figure="neighbours"></figure>

A target below or above every value has a neighbour on one side only. The code treats the missing side as endlessly far away, so the real distance always wins.

What's left is to find where a target falls. We look for the first value at or above it, and compare the target with the middle value.

- If that value is at or above the target, it may be the first one. Nothing after it can be.
- If it is below the target, neither it nor anything before it can be the first.

Either way, about half the places are gone. Repeating this until one place is left is called binary search. The picture below runs it for each target of the same example.

<figure data-figure="search"></figure>

### Why it's correct

Every value before `lo` is known to be below the target. Every value from `hi` on is known to be at or above it. When they meet, the two values around that place are the target's neighbours, and one of them is the closest in the whole list.

So each position gets its true best saving. Only one position may change, so the biggest of those savings is the most the total can drop.

### Three traps

**Fixing the widest gap.** A wide gap may have no close value to copy. In the fourth example, the widest gap is 14, but it saves only 7. Fixing it gives 33. The gap of 13 saves 11 and gives 29.

**Looking at one side only.** Take `nums1 = [1, 2]` and `nums2 = [3, 2]`. The closest value to 3 is 2, just below it. Looking only above finds nothing to copy and returns 2 instead of 1. The test `predecessor-trap` catches it.

**Taking the modulo too early.** The remainder of the total can be smaller than the saving. Subtracting then gives a negative number, as the test `total-just-over-modulus` shows. Take the saving off the full total first. That total can reach about 10 billion, so C++ and Java need a 64-bit integer.

### Cost

Sorting takes O(n log n) time. Each of the `n` searches takes O(log n), which is about 17 looks for 100,000 values. The total is O(n log n) time. The sorted copy takes O(n) space.
