## Sum the others for each position

Every answer leaves out a different number. So each position seems to need a sum of its own.

The direct way does exactly that. For position `i`, start from 0 and add every number except `arr[i]`.

The picture below walks the second example, `arr = [-1, 4, 0, 7]`. Its grid has a row for each answer and a column for each number. Row `i` holds what `out[i]` needs: every number but its own, which is a dot. Each step adds up one row and tints it.

<figure data-figure="each-from-scratch"></figure>

It is correct, but slow. Each of the `n` answers takes `n - 1` additions, so this is O(n²) time. For 100,000 numbers that is about 10 billion additions. Besides the answer list it keeps one sum, so it uses O(1) extra space.

Look down a column of the grid, though. The same number is added again for almost every row.

## Total once, then subtract

Put each row's own number back in. Now every row holds the whole list, so every row has the same sum. We need to work that sum out only once.

That gives the answer for any position:

`others = total - arr[i]`

The picture below runs this on the same example. In the first pass, watch the columns: one addition covers a number for every row. In the second pass, each row loses its own number, and what is left is the answer.

<figure data-figure="one-total"></figure>

### Why it's correct

The total holds every number exactly once, by position. Subtracting `arr[i]` takes out that one position and nothing else. An equal number at another position stays in the sum, as it should.

Negative numbers need no special case. Taking out -1 is `10 - (-1) = 11`, the same as `4 + 0 + 7`. A list with one element gives `arr[0] - arr[0] = 0`.

### Where it goes wrong

The total must be finished before the first subtraction. If you subtract while still adding, each answer misses the numbers after its position. On `arr = [1, 2]` that gives `[0, 1]`, but the answer is `[2, 1]`.

The total can also outgrow its type. With 100,000 numbers of 100,000 each it reaches 10 billion, and a 32-bit integer stops near 2.1 billion. Use a 64-bit integer for the total and the answers in C++ and Java.

### Cost

One pass adds and one pass subtracts, each with constant work per number. That is O(n) time. The answer list takes O(n) space. Besides it we keep only the total and the current answer, which is O(1) extra space.
