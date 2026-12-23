## Check every group of four

Four values must add up to the target, and they can sit anywhere in the list. The same four values may also turn up at several positions, but the answer lists them once.

The simplest way is four nested loops, each starting after the one outside it. Add up every group and keep the ones that make the target. Sort each kept group, so equal groups look the same, and store them in a set, which keeps one copy.

The picture below walks `nums = [5, -1, 6, -3, 3, 1]` with target 7. The grid has one cell for every group. A row holds the first three values, a column the fourth. Each label gives the positions first, then the values.

<figure data-figure="every-group"></figure>

It is correct, because no group is skipped. But each sum settles only one cell. With 200 values there are about 65 million groups. That is O(n⁴) time, which is too slow. We need one sum to settle many groups.

## Sort, fix two values, and search the rest from both ends

Fix two of the four values, and only a pair is missing. That pair must make up the rest of the target. If the list is sorted, we can find it without trying every pair.

So sort the list and fix a first and a second value with two loops. Put a pointer called left on the smallest value after them, and one called right on the largest. Add the four:

- **Too small:** left already has the largest partner there is. No other partner can help it, so move the left pointer to the next larger value.
- **Too large:** right already has the smallest partner there is, so move the right pointer to the next smaller value.
- **Equal to the target:** record the group and move both pointers in.

When the pointers meet or cross, fix the next pair. Walking two ends toward each other like this is called two pointers.

The picture below runs this on the same list. The shaded block holds every group with the fixed pair, and the bracket holds the values still in play. Watch one sum cross out the rest of a row, or the rest of a column. Brute force added all fifteen groups; here nine sums are enough.

<figure data-figure="sweep"></figure>

### Report each group once

Sorting also puts equal values side by side, so copies are easy to step past. There are three places to do it:

- **The first value.** If it equals the one before it, skip it. The earlier copy had all the same partners, and more.
- **The second value.** Skip it for the same reason, but never the one right after the first value. A group may use two equal values from different positions.
- **The pointers.** After a group is found, move each pointer past every copy of the value it just used.

The picture below shows this on six 1s with target 4. All fifteen groups hold the same four values. One is recorded, and the rest are crossed out.

<figure data-figure="repeats"></figure>

### Why nothing is missed

A pointer moves past a value only in two cases. Either no partner in play could make the target with it, or the group it makes is already recorded. So no new group is ever crossed out.

One shortcut breaks this. Stopping once the first value is above the target looks safe, but later values may be negative. With `nums = [-1, -1, -1, -1, 5]` and target -4, the first value is already above the target. The answer is still four -1s.

### Cost

Sorting takes O(n log n). Each fixed pair then costs one sweep of at most `n` steps, since every step moves a pointer inward. There are about n²/2 pairs, so the time is O(n³). The sorted copy of the list takes O(n) space, besides the answer.

Four values near a billion add up to about four billion, more than a 32-bit integer holds. In C++ and Java, add them in a 64-bit type.
