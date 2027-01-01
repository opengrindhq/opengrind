## Count the marks in every part

Two steps hide in one sentence here. First decide which positions are marked. Then count the parts whose number of marks leaves remainder `k`. Many different numbers of marks can pass.

The simplest way is to try every part. Fix a start, then take in one number at a time. Keep the number of marks, and check its remainder after each number.

The picture below runs this on the first example, `nums = [4, 1, 7, 3]` with `modulo = 2` and `k = 1`. The grid beside the list has a cell for every part: the row is its start, the column its end. Each step fills one cell, and it turns green when it passes. Watch for the two parts with 3 marks.

<figure data-figure="every-part"></figure>

It is correct, because no part is skipped. But 100,000 numbers make about 5 billion parts. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many parts at once.

## Running count with a table of remainders

Keep one running count of marks from the front of the list. In the example it goes 0, 1, 2, 3.

Look at the part `7, 3`. The count at its end is 3. The count just before it was 1. The part holds the difference: 3 − 1 = 2 marks.

So we never need to count inside a part. At each number, we ask which earlier counts would make a part that ends here pass. A table says how many times each count came up.

### Exact counts are not enough

A first try asks for a count exactly `k` lower. The picture below runs that. It settles a whole column with one look, but watch the last step.

<figure data-figure="exact"></figure>

The red parts hold 3 marks, and 3 leaves remainder 1 as well. We would also have to ask for the counts `k + modulo` lower, `k + 2 × modulo` lower, and so on.

### Keep the remainder instead

The test only looks at a remainder, so keep only the remainder of the running count. Counts 0 and 2 then become one table entry, and a single look finds both.

Start the table with count 0 seen once, for parts that begin at the front. For each number:

1. If the number is marked, add 1 to the count. Then take the count mod `modulo`.
2. Work out the count needed before the part: the count minus `k`. If that is below 0, add `modulo`.
3. Add that entry of the table to the answer.
4. Count the current count in the table.

<figure data-figure="remainders"></figure>

A running count like this is called a prefix sum: here it adds up marks. The table is a hash map.

### Why nothing is missed

Every part has one end, and one count just before its start. When we reach the end, that earlier count is already in the table. So each part is judged once, and it passes exactly when its earlier count leaves the remainder we look up.

Look up first, then record the count. When `k` is 0, the count needed is the current one. Recording it first would add an empty part at every number. On `nums = [6, 6, 6]` with `modulo = 3` and `k = 0`, that returns 4, but the answer is 1.

In C++, Java and JavaScript, `-1 % 2` is -1, and the table never holds a negative count. That is why the code adds `modulo` before taking the remainder.

### Cost

Each number costs one lookup and one update, which take constant time on average. So this is O(n) time. The table holds at most `n + 1` different counts, so it is O(n) space. An array with one slot for each remainder would need a billion slots when `modulo` is 10^9.
