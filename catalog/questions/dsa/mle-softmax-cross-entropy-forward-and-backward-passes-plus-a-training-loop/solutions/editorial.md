## Stable softmax and gradient steps

The statement gives every formula, so this looks like typing. Two things make it hard. The sums run over rows, classes and features at once, and the obvious code breaks as soon as a score gets large.

### What each row asks for

Turning scores into shares with e is called softmax. The loss, minus the log of the true class's share, is called cross-entropy.

Where does "share minus 1 or 0" come from? A row's loss is the log of the sum of all the e powers, minus the true class's score. Raise one class's score a little. The first part grows by that class's share. The second part takes away 1, but only for the true class. So the slope for a score is its share minus what the share should be. We call that the error.

A weight reaches the score through one value of the row. So its slope is the error times that value.

The picture below adds this up over the fourth example, one row at a time. Watch the green line. The true class got too small a share, so its error is negative.

<figure data-figure="gradient"></figure>

Divide each sum by the number of rows to get the average. Then move every weight by minus `rate` times that. This is gradient descent. The weights must stay fixed until all rows are in, because every row is measured at the same weights.

### Why large scores break it

After that one move, row 0 scores 800.25 for class 0. A double can hold e to the power 709, but not e to the power 710. Python stops with an error. Other languages get infinity, and infinity divided by infinity is not a number.

Only the differences between scores matter. Take the same amount off every score in a row, and every e power shrinks by the same factor. The top and the bottom of each share shrink together, so no share changes.

So take off the row's largest score. The largest power is then e to the power 0, which is 1, and the others are smaller. A power too small to hold becomes 0, which does no harm in the sum.

The loss needs the same care. It becomes the gap between the largest score and the true class's score, plus the log of the new sum. Working out a log of a sum this way is called the log-sum-exp trick. The picture below does it for each row, at the moved weights.

<figure data-figure="shift"></figure>

The gap also keeps the loss right when the true class is far behind. Its share may round to 0, and the log of 0 has no value. The gap is still an ordinary number.

### The training loop

One round is three steps in a fixed order: sum the errors, move the weights, measure the loss. Measuring before the move returns the previous round's loss. On `example-1` that gives 0.6931 instead of 0.3133.

The picture below runs three rounds on the second example. Compare how far the green column grows each time.

<figure data-figure="rounds"></figure>

As the true class's share nears 1, its error nears 0, so the moves shrink by themselves. With large values or a large rate the loss can also go up for a round. That is not a bug, and we record it as it is.

### Cost

Each round visits every row, class and feature twice, once for the slopes and once for the loss. With N rows, C classes and D features, that is O(steps × N × C × D) time. Beyond the answer, we keep one weight and one sum for each class and feature, so O(C × D) space.
