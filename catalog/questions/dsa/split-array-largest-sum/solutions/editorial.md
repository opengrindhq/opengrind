## Cut table over every cut position

Every cut you place changes the parts on both sides of it. You can't pick one good cut without knowing the others.

So settle one part at a time, from the end. The last part has to start at some number. Whatever comes before it is a shorter row, cut into one part fewer. If we already know the best score for that shorter row, one start costs one comparison. Its score is the larger of the two: the best score before it, and the sum of the last part.

The picture below fills those best scores for the first example. Watch the bottom line of the upper table: it holds the score of every start, and the smallest goes into the box.

<figure data-figure="every-last-part"></figure>

Saving the answers to smaller rows and building on them is called dynamic programming. It is correct, because every start of the last part is tried.

But each box walks over every start before it, once for each number of parts. That is O(k × n²) time, and O(n) space for the two rows of boxes. For 1000 numbers and 50 parts it is about 25 million starts.

## Try every cap in turn

Choosing the cuts is hard. Checking a limit is easy. Suppose no part may go over some number, the cap. Then one walk tells you how few parts you need.

Fill the first part as far as the cap allows, then start the next. The picture below does this for the fourth example, under a cap of 5 and then 6.

<figure data-figure="fill-parts"></figure>

Filling as far as possible is safe. Closing a part early only leaves more numbers for the parts after it. So no other way to cut uses fewer parts. Taking the most you can at each step like this is called a greedy check.

The question asks for exactly `k` parts, and a walk may use fewer. That is fine. In the third example, a cap of 9 needs only 2 parts of the 3. Cut any part that has two or more numbers, and no sum grows. There is always one to cut, because `k` is never more than the length.

Now start with the largest number as the cap, since some part must hold it. Raise the cap by one until `k` parts are enough. The picture below does this for the first example.

<figure data-figure="each-cap"></figure>

The first cap that works is the answer, because every smaller one failed. But the answer can be in the millions, and every cap costs a walk over the whole array. That is O(n × sum) time. Keeping the parts takes O(n) space.

## Search the cap, check each cap greedily

If a cap works, every larger cap works too, because the same parts still fit. So the caps split once: too small on the left, large enough on the right. One check in the middle settles a whole side.

Keep two caps, `lo` and `hi`, with the answer always between them. `lo` starts at the largest number. `hi` starts at the sum of everything, which one part can hold. Then check the middle cap, `mid`.

- If `mid` works, drop every larger cap. Move `hi` onto `mid`, which may be the answer.
- If `mid` needs too many parts, drop it and every smaller cap. Move `lo` to `mid + 1`.

The picture below runs this on the first example. A crossed-out cap never needs another check.

<figure data-figure="halve-caps"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A cap is dropped for one of two reasons: it is too small, or a smaller cap also works. The answer is neither, so it is never dropped. `mid` is always below `hi`, so each check shrinks the range until one cap is left.

### A trap

It is tempting to start `lo` at the average share, the sum divided by `k`. In `average-trap`, the numbers 1, 1 and 10 go into two parts, and the average is 6. Under a cap of 6, the walk puts the 10 in a part of its own and counts 2 parts. It never notices that 10 is over the cap, so it returns 6. The answer is 10. Starting `lo` at the largest number rules this out.

### Cost

Each check is one walk over `n` numbers. The sum is at most a billion, so about 30 halvings are enough. That is O(n log(sum)) time. The check only counts parts and keeps one running sum, so space is O(1).
