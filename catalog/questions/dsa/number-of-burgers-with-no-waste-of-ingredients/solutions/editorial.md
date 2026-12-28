## Try every split

Two kinds of slice must both run out at the same moment. A mix that uses up the tomatoes may leave cheese behind, so we can't choose the burgers by looking at one of them alone.

The cheese gives us a start. Every burger takes exactly one cheese slice, so the number of burgers equals the number of cheese slices. What we don't know is how many of them are jumbo.

The simplest way is to try. Start with no jumbo burgers, then one, then two. For each split, count the tomato slices it uses, and stop when the count matches.

The picture below does this for 16 tomato slices and 5 cheese slices. Watch the total in the lower grid: it goes up by the same amount every time.

<figure data-figure="every-split"></figure>

If no split matches, there is no answer, and we return an empty list. Nothing is missed, because every possible number of jumbo burgers gets its turn.

With `c` cheese slices there are up to `c + 1` splits, so this takes O(c) time and O(1) space. That can be 10 million tries for one answer.

## Solve the two equations

The total started at 10 and rose by 2 with each jumbo burger. So we don't need to try. We can work out how many steps of 2 it takes to reach 16.

**A jumbo burger is a small burger with 2 more tomato slices.** Give every burger 2 tomato slices first. Whatever is left can only go on in pairs, and each pair makes one jumbo burger. The picture below hands out the same 16 and 5 slices this way.

<figure data-figure="share-out"></figure>

Written as code, with `t` tomato slices and `c` cheese slices, that is `jumbo = (t - 2 * c) / 2` and `small = c - jumbo`.

You get the same result from algebra. The tomatoes say `4 * jumbo + 2 * small = t`, and the cheese says `jumbo + small = c`. Take the second away from the first twice, and `2 * jumbo = t - 2 * c` is left. This is called solving a system of two linear equations.

### When there is no answer

The sums always give some number, but it may not be a number of burgers. The picture below hands out slices to three burgers, and goes wrong in three ways.

<figure data-figure="no-answer"></figure>

So check before you divide. The tomato count must be even, at least `2 * c` and at most `4 * c`. When all three hold, both counts are whole and neither is below zero.

The checks also cover the zeros. With no slices at all, both limits are 0, so the answer is `[0, 0]`. With tomatoes and no cheese, any tomato is too many.

### Why it's correct

Each step was forced. The cheese fixes the number of burgers, every burger needs its first 2 tomato slices, and the rest can only make jumbo burgers. So there is never a second answer to choose between.

### Two traps

Making jumbo burgers first seems natural, since they use the most tomatoes. But it can take slices that a later burger needs, as the picture below shows.

<figure data-figure="jumbo-first"></figure>

The other trap is forgetting that the tomato count must be even. With 7 tomato slices and 3 cheese slices, one slice is left after giving out 2 each. Half of 1 rounds down to 0, so the code returns `[0, 3]`. Those burgers use only 6 slices, and the right answer is an empty list.

### Cost

There are three checks and a few sums, whatever the size of the input. That is O(1) time and O(1) space.
