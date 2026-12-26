## Try every set of lost rolls

We know the average of all the rolls, but not a single lost roll. Many different sets could be right, and some inputs have none at all.

The simplest way is to try them. Pick a face for the first lost roll, take it off what the lost rolls must add up to, and do the same for the next. If the last roll leaves exactly nothing, the set works. If not, go back and try the next face.

The picture below runs this on the first example.

<figure data-figure="every-face"></figure>

It is correct, because it skips sets only after finding one that works, and any one is accepted. If none works, it has tried them all, and the answer is empty.

But each lost roll multiplies the sets by 6. That is O(6ⁿ) time, and O(n) space for the calls. Ten lost rolls already have about 60 million sets.

## Start from the total

An average is a total divided by a count. We know the average and the count, so we know the total of all the rolls. Take away the recorded rolls, and what is left is what the lost rolls must add up to. Call it `needed`.

Nothing else about the lost rolls matters. So there is nothing to search for: we can build a set with that total directly.

Think of each roll as its pips, the dots on the die. The picture below counts the pips, then fills the lost dice. Watch the purple ones find a place.

<figure data-figure="fill-the-dice"></figure>

First comes a check. The least that `n` dice can show is `n`, all ones. The most is `6 × n`, all sixes. If `needed` is outside that range, return an empty list. In the second example two dice would need 22 pips, and they show at most 12.

Otherwise, divide `needed` by `n`. Every die gets the same share, and the remainder says how many dice get one more pip.

### Why it always works

The pips placed add up to `needed`, because the shares and the leftover pips are all of it. So the average is right.

Every die also shows a real face. At least `n` pips means a share of at least 1. A share of 6 fills every die, so nothing is left over. With any smaller share, one more pip still fits.

### Two ways to go wrong

**Forgetting the remainder.** The picture below gives every die only the rounded-down share, on the test `one-roll-remainder`.

<figure data-figure="pip-forgotten"></figure>

**Checking one end only.** It is easy to ask whether `needed` is too big and forget that it can be too small. It can even be negative, as in the test `too-small-total` below.

<figure data-figure="below-one"></figure>

### Cost

Adding up `m` recorded rolls takes `m` steps, and writing the answer takes `n`. That is O(m + n) time. The answer itself takes O(n) space, and the rest is a few numbers.
