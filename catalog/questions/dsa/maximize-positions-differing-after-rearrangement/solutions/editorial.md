## Try every rearrangement

Next to other letters, a letter that appears only once can always move away. A letter that fills most of the string can't: some of its copies land on each other's old places. We need to know how many.

The direct way is to build every different order of the letters. Count the positions that changed in each, and keep the largest count.

The picture below does this for `s = "aaab"`, which has only four different orders.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But 26 different letters have 26! orders, a number with 27 digits. Each order takes `n` comparisons, so this is O(n · n!) time. The order being built takes O(n) space. We need to build one best order directly.

## Sort the letters, then slide them

Whether a position changes depends only on the letter it had and the letter it gets. So we can line the positions up in any order we like. Sort them by letter, and equal letters form blocks.

Now every letter should leave its own block. Slide the whole row round by the length of the longest block. No block is longer than the slide, so each one moves completely past itself.

The picture below uses `s = "abaaca"`, where the longest block is 4. Watch places 2 and 3, where the slide comes round to the front.

<figure data-figure="slide"></figure>

Four places change and two don't. Only coming round the end can bring a letter back to its own block. That needs a block longer than half the row, and only one letter can have that.

The length of the slide matters. Sliding by only one place leaves letters inside a block on a copy of themselves. On `aabb` that gives 2, but the answer is 4.

Sorting takes O(n log n) time, and the sorted row takes O(n) space. The slide itself is one pass.

## Count the letters

We only want the number of changes, so we don't have to build the row. Look at the most common letter. A copy of it makes a change only on a place that held another letter. If there are more copies than such places, the copies left over have nowhere to go.

Call the largest count `top`. The other places number `others = n - top`. So `forced = max(0, top - others)` copies must go back onto their own letter. The answer is `n - forced`.

The picture below counts `abaaca` again. Each copy stands above a place it can go to, while there are any.

<figure data-figure="crowded"></figure>

The next one counts `abcde`, where there is plenty of room.

<figure data-figure="roomy"></figure>

### Why it's correct

No rearrangement can do better, because the left-over copies have no other place to go. And the slide above reaches exactly this number: only the most common letter ever meets itself, and only its left-over copies do. So every other position really can change.

Keep the zero in `max(0, top - others)`. Without it, `abcde` gives 8 changes in a string of 5 letters. The opposite mistake is to answer `n` every time. On ten `m`s and one `q` that gives 11, but the answer is 2: the `q` trades places with one `m`.

### Cost

Counting is one pass, and finding the largest of 26 counts is constant work. That is O(n) time. There are never more than 26 counts, so it is O(1) space.
