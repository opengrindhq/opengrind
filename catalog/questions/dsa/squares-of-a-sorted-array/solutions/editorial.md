## Square everything, then sort

The input is in order, but its squares may not be. Squaring −6 gives 36, so the smallest number can end up with the largest square.

The simplest way puts the order off. Square every number, then sort the squares. The picture below does this on the last example.

<figure data-figure="square-all"></figure>

It is correct, because a sort puts any list in order. Sorting takes O(n log n) time. The list of squares takes O(n) space.

But look at the columns just before the sort. They fall, then rise. The input was sorted, so its squares always have a simple shape, and the sort didn't use it.

## Fill from the back

A square depends only on how far a number is from zero. In a sorted list, the numbers nearest zero sit together. Walk from there toward either end, and the numbers only get farther from zero. So the largest square is always at one of the two ends.

The smallest square has no such rule. It belongs to the number nearest zero, which can be anywhere. So filling the answer from the front goes wrong. The picture below tries it, writing the smaller end square each time.

<figure data-figure="from-front"></figure>

The first slot needs 1, but the number with that square is between the ends. The ends only tell us the largest square.

So fill the answer from the back. Keep a position `left` at the first number and `right` at the last. Compare their two squares, and write the larger one into the last free slot. Then move that end inward and repeat. Two positions that move toward each other like this are called two pointers.

In the picture below, each number is a column up or down from zero. Watch the ends: no column between them ever reaches farther.

<figure data-figure="from-back"></figure>

### Why it's correct

Removing a number from either end leaves a shorter list that is still sorted. So the same rule holds at every step: the largest square still waiting is at `left` or `right`. It is no larger than any square already placed, so the last free slot is where it belongs.

When the two squares are equal, either can go first. The other one is still at its end, and it goes in on a later step.

Compare the squares, not the numbers. On `nums = [-3, 2]`, 2 is the larger number, but 9 is the larger square and belongs last.

The loop must also place the last number, where `left` and `right` meet. It runs once for each slot, so that number is never left out.

### Cost

Each step fills one slot with constant work, so the time is O(n). The answer itself takes O(n) space. Beyond it, only a few variables are kept, so the extra space is O(1).
