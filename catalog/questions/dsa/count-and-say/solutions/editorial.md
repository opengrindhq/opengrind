## Recurse on the term before

You can't write term `n` straight from the number `n`. Each term describes the one before it, so you need that one first.

The definition is already a recursion. If `n` is 1, return `"1"`. Otherwise ask the same function for term `n - 1`, then describe what comes back.

Describing means splitting the term into runs. A run is a stretch of equal digits next to each other. For each run, write its length, then its digit.

The picture below runs this for `n = 5`. At the start, every call but the last is waiting for the one on its right. Then watch the terms come back, one call at a time.

<figure data-figure="hand-back"></figure>

Only neighbours count. In `1211` there are three 1s, but they sit in two runs. Counting all of them at once would lose their order.

### Cost

Let L be the length of term `n`. From about term 10 on, each term is roughly 30 percent longer than the one before. So most of the reading is in the last few terms. For `n = 30`, all the terms together hold under five times as many digits as the last one. That makes the time O(L).

The strings take O(L) space. On top of that, `n` calls wait on the call stack, though none of them does anything while it waits.

## Loop from the first term

Those waiting calls add nothing. The work only starts at term 1, and it always moves up by one term. So start there: keep the current term in a variable, and replace it `n - 1` times.

What's left is measuring a run. Its length isn't known until you see where it ends. So put `start` on its first digit, and move `end` right while the digits are equal. When `end` stops, the length is `end - start`. Write the length and the digit, and start the next run at `end`.

The picture below builds terms 2 to 5 this way, one run per step. Watch what happens when a term's last run is written: the new term moves up and becomes the one to read.

<figure data-figure="scan"></figure>

Writing a string as lengths and digits like this is called run-length encoding.

### Why nothing is missed

Each run starts exactly where the one before it stopped. So every digit is in one run, and no digit is counted twice.

The last run has no different digit after it. That is why the inner loop also checks `end < len(before)`. The run is written after that loop, so the last one is written like the others.

### A count that carries over

You can also go digit by digit and keep a running count. Then the count must start again with every run. The picture below shows a version that forgets this, for `n = 4`.

<figure data-figure="carried-count"></figure>

The mistake hides at first. Terms 2 and 3 are each made from a single run, so they come out right. Term 4 is the first one made from two runs. With `start` and `end` there is no count to forget: each length is worked out from its own run.

### Cost

The reading is the same as before, so the time is O(L). The current term and the one being built take O(L) space. No calls wait.
