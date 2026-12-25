## Simulate every power, then sort

The sorting is easy once every number has its power. But you can't read a power off a number. 12 takes 9 steps to reach 1, and 11 takes 14.

So find out by walking. Apply the rule until the number becomes 1, and count the steps. Do that for every number from `lo` to `hi`, and keep a pair `(power, number)` for each.

Then sort the pairs. A pair is compared by its first part, and by its second part on a tie. That is exactly the order the question asks for. The answer is the pair at index `k - 1`, because positions start at 1.

The picture below runs this on the first example, the numbers 1 to 6. Watch the right columns of the grid.

<figure data-figure="every-walk"></figure>

### Cost

Let `n` be the count of numbers in the range. Sorting takes O(n log n) time, on top of all the steps walked. The pairs take O(n) space.

With numbers up to 1000, no walk is longer than 178 steps, so this is fast enough. Yet for the range 1 to 1000 it walks 59,542 steps, and those steps pass only 2,228 different numbers. Most of the work is the same few numbers again.

## Memoize each power, then sort

The next number depends only on the number you are at. So two walks that meet stay together all the way to 1. Whatever power we found for the meeting point holds for both.

That gives a rule: **a number's power is one more than the power of the number after it.** So keep a map from number to power, starting with 1 → 0.

One walk now has two halves. Walk forward and note each number passed, until you meet one that is in the map. Then go back along the path, adding one at each number and writing it in the map. The picture below does this for the numbers 1 to 6, one written power at a time.

<figure data-figure="walk-back"></figure>

Going back matters. The number next to the known one gets its power first, and the start gets its power last.

The next picture runs the same code, one number of the range at a time. Watch how few boxes each number has to fill.

<figure data-figure="stop-early"></figure>

The numbers 4 and 5 need no walk at all, because 3 passed through both. Storing answers so that they are worked out only once is called memoization.

### Why it's correct

A power in the map is final: the rule always gives the same walk from the same number. Every walk ends, because every number here reaches 1, and 1 is in the map from the start.

The trap is the tie. The picture below sorts the numbers 10 to 13, where two share a power.

<figure data-figure="tie"></figure>

Placing the larger first gives 13 on `lo = 4, hi = 13, k = 6`, but the answer is 12.

### A detail about size

A walk can climb far above where it began. From numbers up to 1000 it gets as high as 250,504. So use a map, not an array of size `hi`. That height still fits a 32-bit integer.

### Cost

Each different number is written once. So the walks take time in proportion to the count of different numbers reached, and the map takes that much space. For the range 1 to 1000 that is 2,228 numbers instead of 59,542 steps.

Sorting adds O(n log n) time, and the pairs add O(n) space.
