## Sweep until nothing changes

The hard part is that one child's candies depend on a neighbor's, and that neighbor's depend on the next one along. Raise one child and another may need raising too.

The plain way is to keep fixing. Give everyone one candy, then sweep the row from left to right. A child who outrates a neighbor but holds no more candy than that neighbor goes up to one more. Sweep again until nothing changes.

No raise is ever wasted. Each one is the least that rule allows, so the counts stop at the smallest that work.

The picture below runs this on ratings that fall all the way, `[5, 4, 3, 2, 1]`. Watch how many ratings turn green in each sweep.

<figure data-figure="sweeps"></figure>

On a falling row, each child moves before the one on its right has moved. So a sweep settles only one more child. A falling row of 20,000 children takes 20,000 sweeps of 20,000 children, or 400 million looks. That is O(n²) time in the worst case, and O(n) space for the counts.

## One pass each way, keep the larger

The sweeps are slow because they mix two rules that travel in opposite directions. The rule about the left neighbor passes counts to the right. The rule about the right neighbor passes them to the left. Take one rule at a time, in its own direction, and one pass is enough.

First the left neighbor. Walking from left to right, the count on the left is already final when we need it. If the rating rises, take one more than that count. If not, one candy is enough. The picture below walks the fourth example.

<figure data-figure="left-pass"></figure>

Now do the same for the right neighbor, walking from right to left. Keep these counts in a second array.

<figure data-figure="right-pass"></figure>

Each child now has two counts, and each is a minimum. Fewer than `left[i]` breaks a rule on the left. Fewer than `right[i]` breaks one on the right. So give the larger of the two.

<figure data-figure="keep-larger"></figure>

### Why the larger count breaks nothing

Raising a child could upset a neighbor, so check one pair. Say child `i` rates higher than child `i - 1`. Then `left[i]` is one more than `left[i - 1]`.

Child `i - 1` rates lower than its right neighbor, so its right count is only 1. It is given `left[i - 1]`, and child `i` gets at least `left[i]`, which is more. The same argument holds from the other side.

### The trap: one array, overwritten

Using one array for both passes works only if the second pass never lowers a count. On `[1, 2, 3, 2]`, the child rated 3 needs three candies because of its left side. The picture below sets it from the right side alone.

<figure data-figure="overwrite"></figure>

### Cost

There are three walks over the row, two to fill the counts and one to add them up. Each does constant work per child, so this is O(n) time. The two arrays of counts take O(n) space.
