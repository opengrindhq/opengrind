## One pass, moving the split right

A score depends on both parts of the array, so every split seems to need its own count. Several splits can also tie for the best, and all of them are answers.

### Count every split first

The simplest way is to try them all. For each split, count the 0s in the left part and the 1s in the right part. Their sum is the score.

The picture below does this for the first example, `[1, 0, 1, 1, 0]`. The bar is the split, and every element that scores is green. So the score is the number of green elements in the row.

<figure data-figure="every-split"></figure>

It is correct, because no split is skipped. But an array of 100,000 elements has 100,001 splits, and each count reads the whole array. That is about 10 billion looks, or O(n²) time, which is too slow.

### What one move changes

Compare two neighbouring rows of that picture. The bar moves past one element, and that element goes from the right part to the left. Every other element stays on its side, so it scores what it scored before.

<figure data-figure="one-place-right"></figure>

So only the element that is passed matters:

- **It is a `1`.** It scored on the right, and it scores nothing on the left. The score goes down by 1.
- **It is a `0`.** It scored nothing on the right, and it scores on the left. The score goes up by 1.

There is no need to count a row again. At split 0 every element is on the right, so the score is the number of 1s. After that, each score comes from the one before it.

The code carries the score as two counts, the 0s on the left and the 1s on the right. A count carried along like this is called a running total. Storing such a count for every position is known as prefix sums. Here the latest value of each is enough.

In the picture below, watch the green elements and the new score at each step. They always agree.

<figure data-figure="one-pass"></figure>

### Ties and higher scores

The question wants every split with the best score, so the code keeps a list:

- **A tie** joins the list. Code that skips ties returns only `[0]` for `[1, 0, 1, 0]`, but splits 0, 2 and 4 all score 2.
- **A higher score** empties the list and starts it again with the new split.

The second example, `[0, 1, 0, 0]`, needs both.

<figure data-figure="better-score"></figure>

### Why nothing is missed

The pass meets every split from 0 to `n`, and each score is exact. A split is dropped only when a higher score has been seen, so it can't be an answer. At the end, the list holds every split with the best score.

### The split after the last element

There is one more split than there are elements. A loop that makes one step for each element never scores split `n`. The picture below shows that slip on `[1, 0, 0, 0]`, where split 4 is the only answer.

<figure data-figure="one-short"></figure>

The code runs `i` up to `n`. At `n` it scores the split, but there is no element left to pass.

### Cost

One pass counts the 1s and one pass moves the split. Each element takes constant work, so the time is O(n). Besides the answer we keep two counts and the best score, which is O(1) space. The answer can hold about half of the splits, so it takes O(n).
