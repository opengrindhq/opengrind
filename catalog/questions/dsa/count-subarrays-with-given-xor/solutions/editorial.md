## Check every subarray

A subarray can start anywhere and end anywhere after that. Taking in one more number can raise the XOR or lower it, so we can't tell early that a start is hopeless.

The simplest way is to try them all. Fix a start, then take in one number at a time. After each number, compare the XOR with `target`.

The picture below runs this on `arr = [2, 7, 7, 5]` with `target = 5`. In binary, 2 is 010 and 7 is 111. They differ in the first and last digits, so 2 XOR 7 is 101, which is 5. The grid has a cell for every subarray: the row is its start, the column its end. Each step fills one cell, and an XOR of 5 turns green.

<figure data-figure="every-subarray"></figure>

It is correct, because no subarray is skipped. But 50,000 numbers make about 1.25 billion subarrays. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many subarrays at once.

## Count earlier running XORs in a map

Keep one running XOR from the front of the array. In `[2, 7, 7, 5]` it goes 2, 5, 2, 7.

Now look at the subarray `7, 7, 5`. Everything so far gives 7, and everything before the subarray gives 2. A number XORed with itself is 0, so XORing those two results cancels the front they share. The picture below shows what is left.

<figure data-figure="front-cancels"></figure>

So the subarray gives 7 XOR 2 = 5, and we never took in its numbers one by one.

Now turn that around. Since 7 XOR 2 = 5, also 7 XOR 5 = 2. A subarray ending here gives `target` exactly when the running XOR before it was the current one XORed with `target`. We only ask how many times that earlier value came up.

Keep a table from each running XOR to the number of times it came up. It starts with 0 counted once, for subarrays that start at the front. For each number:

1. XOR it into the running XOR.
2. Work out the value needed: the running XOR, XOR `target`.
3. Add that value's count in the table to the answer.
4. Count the running XOR in the table.

The picture below runs this on the same array. Each row of the grid is now labelled with the running XOR before its subarrays. Watch the last step: the needed 2 came up twice, so one look finds two subarrays.

<figure data-figure="running-xors"></figure>

A running XOR like this is called a prefix XOR. The table is a hash map.

### Why nothing is missed

Every subarray has one end, and one running XOR just before its start. When we reach that end, the earlier value is already in the table. So each subarray is judged once, at its end, and the table counts every start that works.

The count matters. A table that only remembers whether a value was seen finds one subarray at that last step, not two. It returns 2, but the answer is 3.

The order matters too: look up first, then count the new running XOR. If `target` is 0, the needed value is the current one. Counting it first would add an empty subarray.

### Cost

Each number costs one lookup and one update, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different values, so it is O(n) space.
