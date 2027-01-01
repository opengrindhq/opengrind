## Try every start

Groups of five overlap, so it is easy to lose track when you count them by eye. In `[1, 2, 3, 4, 5, 6]`, the groups `1..5` and `2..6` share four elements, and both count.

A group has a fixed size, so its start fixes the whole group. A group that starts at position `start` ends at position `start + 4`. That means each position gives at most one group.

So we try every position as a start. If the group's end is still inside the list, we add one to the count.

The picture below runs this on the third example, `[7, -2, 0, 9, 3, 8, 1]`. Watch the rows of the grid: the group moves one place right at each step, until it runs out of elements.

<figure data-figure="every-start"></figure>

A group of fixed size that moves along a list like this is called a sliding window. Often we look inside the window, to add up its values for example. Here we only ask whether it fits.

This tries `n` starts for a list of `n` elements, so it takes O(n) time. It keeps three numbers, so it uses O(1) space. That is fast enough to pass, but the loop never reads a single value. The answer depends only on the length.

## Count the places a five-element group fits

The starts that fit are not scattered. They run from position 0 to the start of the last group, with no gaps. So we can find the last start and skip the loop.

The last group is the last five elements. That leaves `length - 5` elements before it. Positions count from 0, so the last group starts at position `length - 5`.

The picture below shows it on the same list of seven. The last group starts at position 7 - 5 = 2. So the starts that fit are positions 0, 1 and 2, which makes three groups.

<figure data-figure="last-group"></figure>

The four positions marked no are the same four starts that failed in the loop. In a list of five or more, the last four positions never have room for a group.

### Why it's correct

Every start from 0 to `length - 5` leaves at least five elements, so its group fits. Any later start leaves four or fewer, so its group doesn't. Different starts are different subarrays, even when the values match. So counting the starts counts every subarray once.

The easy mistake is to return `length - 5`. That is the last start, not the number of starts. From 0 to 2 there are three positions, not two. On `[1, 2, 3, 4, 5]` the mistake returns 0, but the whole list is one group.

So the count is `length - 5 + 1`, which is `length - 4`.

### Short lists

With fewer than five elements, no group fits, so the answer is 0. For four elements the formula gives 0 by itself. For fewer it goes below zero, and a count can't be negative. On `[3, -3]` it gives 2 - 4 = -2.

So the code takes the larger of `length - 4` and 0.

### Cost

The code reads the length and does one subtraction and one comparison. That takes the same time for any list, so it is O(1) time and O(1) space.
