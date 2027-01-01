## Check every run

Playing out the moves is slow, and it's hard to know which pair to pick. So first we need a test that says whether a run can be cleared at all.

Write the numbers in binary, one per row. A move on bit `k` removes two 1s from one column and changes nothing else. So each column is its own small puzzle: pair off its 1s. The picture below does this for `nums = [1, 2, 3, 4]`.

<figure data-figure="pair-off"></figure>

A column with an even number of 1s always clears. A column with an odd number always keeps one. So a run is balanced exactly when every bit is set in an even number of its numbers.

XOR checks all the columns at once. It compares numbers bit by bit, and a bit of the result is 1 only when an odd number of them have that bit. So a run is balanced exactly when its XOR is 0. For 1, 2, 3 it is 0; with the 4 it is 4.

Now try every run. Fix a start, then take in one number at a time and watch for an XOR of 0. In the grid below, the row is the start of a run and the column its end.

<figure data-figure="every-run"></figure>

No run is skipped, so this is correct. But 100,000 numbers make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow. We need to settle many runs at once.

## Count matching running values

Keep one running XOR from the front of the list. For `[1, 2, 3, 1, 0]` it goes 1, 3, 0, 1, 1.

After the whole list it is 1. After only the first number it was also 1. Any number XORed with itself is 0, so XORing those two values cancels the front they share. The picture below shows what is left.

<figure data-figure="front-cancels"></figure>

The numbers in between have an XOR of 1 XOR 1 = 0, so they are a balanced run. We never had to look at them again.

That holds everywhere: a run is balanced exactly when the running XOR before it equals the running XOR at its end. So at each number we ask one question: how many times did this value come up before?

Keep a table from each running XOR to its count. It starts with 0 counted once, for runs that begin at the first number. For each number:

1. XOR it into the running XOR.
2. Add that value's count in the table to the answer.
3. Count the value in the table.

Each row of the grid below is labelled with the running XOR before its runs. Watch the last step: 1 came up twice before, so one look finds two runs.

<figure data-figure="running-xors"></figure>

A running XOR like this is called a prefix XOR. The table is a hash map.

### Why nothing is missed

Every run has one end and one running XOR just before its start. When we reach the end, that earlier value is already in the table. So each run is judged once, at its end.

Two details matter:

- **Start with 0 counted once.** With an empty table, `[5, 5, 2]` returns 0, but the answer is 1. The run 5, 5 begins at the first number, and nothing stands for the point before it.
- **Look up first, then count the new value.** The other way round, each number matches itself, which adds an empty run every time.

### Cost

Each number costs one lookup and one update, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different values, so it is O(n) space. The answer can pass 5 billion, so count in 64 bits.
