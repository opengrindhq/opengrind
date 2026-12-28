## Keep the common value in each residue class

One element sits in up to `k` windows, so changing it to fix one sum shifts all the others. And we aren't told which sum to aim for.

Trying every way to change the list is hopeless. Even choosing only which elements to change gives `2^n` choices. So we ask what equal sums force on the list.

### Slide the window by one

Take two neighbouring windows. They share all but two elements: one leaves on the left, one comes in on the right. The picture below shows it with `k = 3`.

<figure data-figure="slide"></figure>

The shared part adds the same to both sums. So the sums are equal only when `arr[i] = arr[i + k]`. This must hold at every position. An element therefore matches the one `k` places later, which matches the next one, and so on.

That splits the list into `k` groups. Positions with the same remainder when divided by `k` are in the same group, called a residue class. Each group must end up holding one value.

### Settle each group on its own

Write the list in rows of `k`, and each group becomes a column. Which value should a column hold? Any value is allowed, so choose the one that saves the most elements: its most common value. The rest of the column changes.

The picture below settles one column a step. Watch the crossed-out elements on the left and the finished list filling up on the right.

<figure data-figure="columns"></figure>

The first two columns have a value that appears twice, so each needs one change. In the last column 1 and 4 tie. Keeping either costs one change. We keep 2 + 2 + 1 = 5 elements of 8, so the answer is 3.

### Why it's correct

Equal sums force each column to hold one value, so no solution can keep more than the most common value's count in any column. And that many is enough. Once every column holds one value, each slide swaps an element for an equal one, so no sum changes.

Columns can hold different values. That is where a tempting shortcut fails: keep the most common value of the whole list and change everything else. The picture below runs it on `[1, 2, 1, 2]` with `k = 2`.

<figure data-figure="one-value"></figure>

The shortcut returns 2. The answer is 0, because every window already adds up to 3.

### Cost

Each element is in one column and is counted once, so this is O(n) time. The counts of one column hold at most one entry per element, so it is O(n) space. The worst case is `k = 1`, where the whole list is one column.
