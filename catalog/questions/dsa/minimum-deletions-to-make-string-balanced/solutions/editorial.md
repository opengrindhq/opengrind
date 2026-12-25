## Try every split point

A `b` clashes with every `a` after it, and deleting either one fixes that clash. One deletion can fix many clashes at once, so it is hard to pick letters one at a time.

Think about what is left at the end instead. It is a block of a's, then a block of b's, and either block may be empty. So there is a split in `s`: to its left only a's stay, and to its right only b's stay.

Once the split is fixed, so is the cost. Every b on the left must go, and every a on the right must go. A string of length `n` has `n + 1` places to split, counting both ends. Try them all and keep the smallest total.

The picture below does this for `abaabba`. Each row is one split, and the red letters are the ones that go.

<figure data-figure="every-split"></figure>

The best split has four letters on its left and costs 2. The two end rows, which keep only b's or only a's, cost 4 and 3. Checking only those two would miss the answer.

This is correct, because every balanced string we could end with has a split. But each row counts all `n` letters again. That is O(n²) time and O(1) space. For 100,000 letters it is about 10 billion reads.

## Count b's before and a's after with arrays

Neighbouring splits differ by a single letter, so most of that counting is repeated. We can count once and write the numbers down.

One pass from the left stores how many b's come before each split. One pass from the right stores how many a's come after it. These running counts are called prefix and suffix counts. Now a split costs one addition.

In the picture below, watch which count changes as the split moves. A b that moves to the left side adds one deletion. An a that moves there saves one.

<figure data-figure="two-counts"></figure>

The sums match the brute force, row for row. Three passes make O(n) time. The two arrays hold `n + 1` numbers each, so it is O(n) space.

## Scan once, keeping the b count and the best cost

We can drop the arrays too. Suppose we already know the fewest deletions that balance the first part of the string. What does one more letter change?

A new b changes nothing. What we keep of the earlier part is a's then b's, and a b at the end still fits.

A new a has two choices, shown below for the last a of `abaabba`.

<figure data-figure="two-choices"></figure>

- **Delete it.** The cost is one more than the fewest so far.
- **Keep it.** Then no b may stay in front of it, so every earlier b goes. The cost is the number of b's so far.

The new fewest is the smaller of the two. So we need only two numbers: the b's so far and the fewest deletions so far.

The picture below runs this on the whole string. Watch the two arrows at each a: they show which number each choice reads.

<figure data-figure="one-pass"></figure>

At position 3, keeping the a is cheaper, because one deleted b pays for the a's at positions 2 and 3. At position 6 there are three earlier b's, so deleting the a wins. The answer is 2, as before, but each letter was read once.

Working out the best answer for each longer part from the one before it is called dynamic programming. Here each answer needs only the previous one, so two variables are enough.

### Why nothing is missed

A new a is either deleted or kept. If it is deleted, the part before it should be balanced in the cheapest way, and we know that cost. If it is kept, every b before it must go, and that has one fixed cost. There is no third case.

Two shortcuts break this. Counting only the places where a b sits right before an a gives 1 on `bbbaaa`, but the answer is 3. Deleting every b that has an a after it gives 2 on `abba`, but deleting the last a costs 1.

### Cost

Each letter takes constant work, so this is O(n) time. Two numbers are stored whatever the length, so it is O(1) space.
