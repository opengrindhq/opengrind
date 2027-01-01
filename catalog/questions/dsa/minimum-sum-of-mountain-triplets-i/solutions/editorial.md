## Check every triple

The middle value must be higher than one value on each side. But a low sum also wants a low middle, so we can't just take the smallest values in the list.

The simplest way is to try every triple of positions `a < b < c`. Keep a triple only when both ends are lower than the middle. Remember the smallest sum, and start the answer at -1 in case no triple counts.

The picture below walks the last example, `nums = [5, 2, 7, 4, 3]`. Each column of the grid is one triple. An end that is not lower than the middle is crossed out.

<figure data-figure="every-triple"></figure>

Nothing is skipped, so this is correct. Five values make only 10 triples, and the 50 values allowed here make 19,600. That is fast enough to pass. But the count grows with the cube of the length: O(n³) time, with O(1) space.

Look at the four triples whose middle is 7. They cost 16, 15, 13 and 12. Only the last one mattered.

## Smallest value on each side

Hold the middle still. Its own value is part of every sum, so only the two ends are left to choose. The two choices don't affect each other.

A lower end always makes a lower sum. So the left end should be the smallest value before the middle, and the right end the smallest value after it. The picture below shows this for the middle 7.

<figure data-figure="one-middle"></figure>

Scanning both sides again for every middle would repeat work. The smallest value left of a position is easy to get from the position before it. It is the smaller of two numbers: the smallest so far, and the value we just passed.

So one walk from the left fills a list called `before`. A running smallest like this is called a prefix minimum. Watch the order in the picture: each step writes first, and only then lets its own value join.

<figure data-figure="left-pass"></figure>

A walk from the right fills `after` in the same way. This one is a suffix minimum.

<figure data-figure="right-pass"></figure>

Now each position gets one turn as the middle. Two lookups give its best ends. The middle counts only if it is above both.

<figure data-figure="check-middles"></figure>

### Why nothing is missed

Every peak triple has some middle, and every position is tried as one. For that middle, no ends give a smaller sum than the smallest value on each side.

Rejecting a middle is safe too. If the smallest value on one side is not lower than the middle, no value on that side is. An empty side holds a huge number, drawn as ∞, so the same test rejects it.

Check both sides, not just one. On `nums = [1, 2, 3, 4, 5]`, code that only checks the left adds up 1, 2 and 3 and returns 6. There is no peak, so the answer is -1.

### Cost

There are three passes over the list, and each step does constant work. That is O(n) time. The lists `before` and `after` hold one value for each position, so the space is O(n).
