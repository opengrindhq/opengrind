## Check every set of k digits

Two rules must hold at once: the set has exactly `k` digits, and they add up to `n`. Until the last digit is picked, we can't be sure of either.

The simplest plan is to list every set of `k` digits, add up each one, and keep the ones that match. To list each set once, write its digits in increasing order.

The picture below picks 8 digits that add up to 40. Watch how each total is only known once all 8 digits are in place.

<figure data-figure="every-set"></figure>

Nothing is missed, because every set is checked. There are few of them, too. The most for any `k` is 126, when `k` is 4 or 5.

The number of ways to pick `k` things from 9 is written C(9, k). Adding up one set takes `k` steps, so the time is O(C(9, k) · k). Besides the answer, only the current set is stored, which is O(k) space.

This passes. But it can build many sets that were too big before their last digit was added.

## Pick digits in increasing order

Build a set one digit at a time, and keep track of the sum still needed. Two rules then save most of the work.

- **Only a bigger digit may come next.** After a 2 comes a 3 or more. So no digit repeats, and each set is built in one order only.
- **Stop when the next digit is more than the sum still needed.** Every digit after it is bigger still, so none of them can fit.

When the set has `k` digits, keep it if nothing more is needed. Either way, take the last digit back and try the next one. Building a set and undoing the last pick like this is called backtracking.

The picture below finds pairs that add up to 5. Each line down the tree takes one digit. The grid beside it has a cell for every pair, so you can see what each step rules out.

<figure data-figure="increasing"></figure>

There are 36 pairs, and only four are built. The other cells are crossed out without adding anything up. With a bigger `k`, the tree is deeper, and stopping early cuts off everything below that point.

### Why nothing is missed

Any set can be written in increasing order, and the search tries its digits in that order. It skips a digit only when that digit, or a smaller one before it, is already more than the sum still needed. No set that adds up to `n` can hold such a digit there.

### Two slips to avoid

The next pick must start at `digit + 1`. If it starts at `digit`, the same digit can be taken again. The picture below shows this with 2 digits and a sum of 2.

<figure data-figure="repeated-digit"></figure>

The other slip is to forget the size. In the pairs above, 5 alone adds up to 5, but it is only one digit. The test `triples-sum-twelve` catches this: 4 and 8 add up to 12, but the set needs three digits.

Also save a copy of the set, not the set itself. The search keeps changing it.

### Cost

Every place in the tree stands for a different set of digits. Nine digits have 2^9 = 512 sets, counting the empty one, so the tree has at most 512 places. Copying an answer takes `k` steps. That gives O(2^9 · k) time, which is a small constant.

Besides the answer, we store the current set and the open calls. Both go at most `k` deep, so that is O(k) space.
