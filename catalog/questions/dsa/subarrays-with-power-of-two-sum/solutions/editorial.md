## Check every subarray

A subarray can start anywhere and end anywhere after that. Its sum may match any of several powers of 2, so there is no single target to look for.

The simplest way is to try them all. Fix a start, then take in one number at a time and keep the sum. After each number, check whether the sum is a power of 2.

The check is a small bit trick. A power of 2 has a single 1 in binary, and subtracting 1 turns that bit off and every lower bit on. So `total & (total - 1)` is 0 for powers of 2. It is 0 for a total of 0 too, so we also ask for `total > 0`.

The picture below runs this on `nums = [3, 1, 0, 2]`. Each cell of the grid is one subarray: the row is its start, the column its end.

<figure data-figure="every-subarray"></figure>

It is correct, because no subarray is skipped. But 2,000 numbers have about 2 million subarrays, and we add up every one. That is O(n²) time. Apart from the answer, it is O(1) space. It fits the limits here, but doubling the list makes it four times slower.

## Running totals with a map

Most of those sums are not powers of 2. We would like to go straight to the ones that are.

Keep a running total from the front of the list. In `[3, 1, 0, 2]` it goes 3, 4, 4, 6. Now look at the last two numbers, 0 and 2. The total after it is 6. The total before it was 4. Their sum is what was added in between: 6 − 4 = 2.

So fix the end, and pick a power `p`. The sum is `p` exactly when the total before the start is the current total minus `p`. We don't add anything up. We only ask which starts have that total before them.

Keep a table from each total to the starts that have it before them. It opens with total 0 at start 0, for subarrays that begin at the front. For each end:

1. Take each power of 2 that is no bigger than the current total.
2. Look up the current total minus that power. Every start listed there gives an answer.
3. Add the next position to the table, under the current total. After the last number that is one past the end, and nothing looks it up.

The picture below runs this on the same list. Watch the table when the last number, 2, comes in. One look finds two starts, because the 0 left the total at 4.

<figure data-figure="running-totals"></figure>

A running total like this is called a prefix sum. The table is a hash map.

The answers come out grouped by end, so we sort them before returning.

### Why nothing is missed

Every subarray has one end and one total before its start. By the time we reach that end, the total is in the table. If the sum is a power of 2, that power is no bigger than the current total, because no number is negative. So we try it, and we find the start.

A sum of 0 never gets in. The smallest power is 1, so we never look up the current total itself.

### Why the table keeps every start

It is tempting to store one start for each total, the newest. A 0 in the list breaks this: it leaves the total the same, so two starts share it. The picture below shows it on `nums = [1, 0, 1]`.

<figure data-figure="newest-only"></figure>

### Cost

Let `S` be the sum of the whole list and `k` the number of answers. Each end tries about log S powers, one lookup each. Here `S` is at most 2 million, so that is at most 21 lookups. Sorting the answers adds k log k. The time is O(n log S + k log k).

The answer itself can be long. With many zeros around a single 1, about half of all subarrays count, and any method must write them all out.

The totals, and the starts in the table, take O(n) space besides the answer.
