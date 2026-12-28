## Expand the counts into the full sample and sort it

Reading statistics off a sorted list is easy. Here we have no list, only 256 counts.

So write the list out. If 20 has a count of 3, write 20 three times. The ends of the sorted list are the minimum and the maximum. The number in the centre is the median, and the mode is the value written most often.

The picture below does this on example 4. The code sorts the list at the end. Here that changes nothing, because the values were written smallest first. Watch the list grow by one box for every number in the sample.

<figure data-figure="write-out"></figure>

The answers are right, but the list is as long as the sample. A sample can hold a billion numbers. If `S` is the size of the sample, this takes O(S) space and O(S log S) time to sort. That is too slow, and it won't fit in memory.

## Walk the counts once, reading the middle from a running total

The list only repeats what the counts already say. All copies of a value are the same, so we can handle them together.

### Minimum, maximum, mean and mode

Walk the values from 0 to 255 and skip those with a count of zero. The first one left is the minimum and the last is the maximum.

Three copies of 20 add 20 × 3 to the sum, and 3 to how many numbers there are. One pass over the values gives both, and the mean is one divided by the other. The same pass remembers the value with the largest count, which is the mode.

<figure data-figure="add-up"></figure>

### The median

The median needs a place, not a sum. In the sorted sample, equal numbers sit side by side. So each value holds one run of places, right after the runs of all smaller values.

Number the places from 0. Walk the values from the smallest and add up their counts. This running total is how many places we have passed. The first value that takes it above place `p` is the value at place `p`.

An odd sample has one central place, `total // 2`. An even one has two, `total // 2 - 1` and `total // 2`, and the median is the midpoint of their values. The picture below finds both. Each value's run of places starts where the one above it ended.

<figure data-figure="places"></figure>

The comparison must be "more than". After 10 and 20, four places are passed: 0, 1, 2 and 3. Place 4 belongs to the next value, 40. Stopping when the total equals 4 would return 20 for both places, and a median of 20 instead of 30.

Taking only one central place is the other mistake. The picture below makes it on the test `even-middle-differs`.

<figure data-figure="one-middle"></figure>

The two central numbers differ whenever the centre falls between two runs. A sample with an odd size never shows this.

### Large numbers

The sum of the sample can reach 255 × 10⁹, which doesn't fit in a 32-bit integer. Use a 64-bit one, and divide as floating-point numbers.

### Cost

Let `V` be the number of possible values, here 256. We walk the counts once for the sums, and once or twice more for the median. That is O(V) time, whether the sample holds ten numbers or a billion.

Only a few totals are kept, so the extra space is O(1). The Python code first copies the values that appear into a dictionary, to skip the zeros once. It never holds more than 256 entries, however large the sample is.
