## Try every cut

At some places in the array two different pieces fit, a pair and a triple. Nothing there tells you which one lets the rest be cut.

So try both. Call the place where the next piece begins a start. Keep a pile of starts still to try, holding only 0 at first. Take a start off the pile and look at the next two values, then the next three. Each good piece leads to a new start just after it, which goes on the pile. Reaching the end of the array means the whole array is cut, so the answer is `true`. If the pile runs out first, no cut works.

Step through the search on four twos, `[2, 2, 2, 2]`. Watch the first cut fail, and the search go back for the other choice.

<figure data-figure="search"></figure>

No cut is missed, because every good piece at every start is tried. But the search doesn't remember which starts it has already worked out. The next picture runs it on `[2, 2, 2, 2, 2, 9]`, and start 5 comes up twice.

<figure data-figure="repeat"></figure>

Each start can lead to two more, so the work can grow like 2^n for `n` values. That is O(2^n) time at worst. The pile never holds more than about `n` starts, so the space is O(n).

## Fill the boxes from the front

Whether the values from a start can be cut never changes, so it should be worked out once. The same is true from the other end, for the values up to some point. That way round, the answers come in order, with no pile.

Give each number of first values a box. Box `k` says whether the first `k` values can be cut. Look at the last piece of such a cut. It has two values or three, so there are only two ways to fill the box with `true`:

- the last two values are a pair, and box `k - 2` is true;
- the last three values are an equal triple or a rising triple, and box `k - 3` is true.

Box 0 is true, since there is nothing to cut. Box 1 is false, since no piece has one value.

Step through the first example below. At box 4 the pair 7, 7 is there, but the box before it is false. One value later, a pair of 7s does work.

<figure data-figure="boxes"></figure>

Building each answer from smaller answers already worked out is called dynamic programming.

### Why it's correct

The two boxes a step reads are already final, because they are further left. Together they cover every last piece, so a box is false only when no cut exists. The answer is the last box.

The tempting shortcut is to take a triple whenever one fits. The picture below runs it on the four twos again. It never goes back, so it misses the two pairs.

<figure data-figure="greedy"></figure>

The other trap is the rising triple. It must go up by exactly one each step. A check that the values only go up accepts `[1, 3, 5]`, which has no good piece at all.

### Cost

Each box reads two others and compares at most three values, so the loop takes O(n) time. The boxes take O(n) space. Only the last three are ever read, so three variables would be enough, for O(1) space.
