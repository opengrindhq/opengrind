## Multiply the others for each position

Each answer leaves out one number, and a different one each time. Division is not allowed, so you can't build one total and take a number back out of it.

The direct way builds each answer on its own. For position i, start from 1 and multiply every number except `nums[i]`.

The picture below walks the first example, `nums = [2, 3, 4, 5]`. Its grid has a row for each answer and a column for each number. Row i holds what `answer[i]` needs: every number but its own, which is a dot. Each step multiplies one row and tints it.

<figure data-figure="every-other"></figure>

It is correct, but slow. Each of the n answers takes n - 1 multiplications, so this is O(n²) time: about 10 billion multiplications for 100,000 numbers. Look at the grid, though. Each row differs from the row above by one number, one swapped for another, and the work is still done again from scratch.

Besides the answer list it keeps one product: O(1) extra space.

## Prefix and suffix arrays

Split each row at its dot. Everything left of the dot is the product of the numbers before i. Everything right of it is the product of the numbers after i. The answer is the left part times the right part.

Each part grows by one number from its neighbour. The product of everything before i is the product of everything before i - 1, times `nums[i - 1]`. So one walk from the left fills a whole array, `prefix`, with one multiplication per box. One walk from the right fills `suffix` the same way. A third walk multiplies them: `answer[i] = prefix[i] * suffix[i]`.

Nothing is left of position 0 and nothing is right of the last position. Those boxes hold 1, the product of no numbers, so they change nothing they multiply.

The picture below runs this on the same example. Watch each new box: it reads only the box before it and one number.

<figure data-figure="two-arrays"></figure>

Three walks of the list take O(n) time. The two extra arrays take O(n) space.

## Two passes into the output

Each `suffix` value is used once. Walking from the right, one running product can hand each answer its right part as it arrives, so the right parts need no array. The left parts can go straight into the answer list.

Pass one walks from the left with `left`, the product of everything before i. It writes `left` into `answer[i]`, then multiplies `nums[i]` into `left`. Pass two walks back from the right with `right`, the product of everything after i. It multiplies `right` into `answer[i]`, then multiplies `nums[i]` into `right`.

The picture below runs this on the same example, with the same grid. Pass one tints each row's left part, and pass two its right part.

<figure data-figure="two-passes"></figure>

### Why it is right

When pass two reaches position i, `right` holds every number after i, and not `nums[i]`: that is multiplied in only after `answer[i]` uses it. The same holds for `left` in pass one. So each answer ends as its left part times its right part, every number but its own.

The order inside each step matters. If pass two multiplies `nums[i]` into `right` first, each answer counts its own number too. On the first example, every answer becomes 120, the product of all four.

### Zeros

No step divides, so a zero is just another number. It turns every product that includes it into 0 and leaves the rest alone. Take `[3, 0, 4, 2]`, the test `one-zero-middle`. The zero's own answer is 3 × 4 × 2 = 24, and every other answer is 0.

Two near-misses fail this test. Dividing one total by each number fails at once: the total is 0, and 24 can't be got back from 0. Returning all zeros whenever a zero appears loses the 24.

### Cost

Two walks of the list take O(n) time. Besides the answer list, which the question asks for, only `left` and `right` are kept: O(1) extra space.
