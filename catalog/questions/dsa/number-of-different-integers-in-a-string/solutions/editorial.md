## Drop each run's leading zeros, then count the different ones

Reading the runs is the easy part. The same integer can come twice, and it can be written in more than one way.

### Compare with every integer kept so far

The simplest way is to keep a list of the different integers met so far. For each run, look through the whole list, and add the run only if it isn't there.

A word of 1,000 characters can hold up to 277 different integers. Comparing each one with all those before it takes about 38,000 comparisons. Double the word and the work is nearly four times as much. It is never worse than O(n²) time.

A set does the same job without the search through a list. It keeps one copy of each item, so adding one it already holds changes nothing. Its size is the count.

The picture below runs this on the third example. Watch the set: it grows only when a run is new.

<figure data-figure="repeats"></figure>

### The same integer, written two ways

A set compares text. So what happens to a run with a leading zero? The next picture puts each run in as it is written, on the first example.

<figure data-figure="as-written"></figure>

Two spellings of one integer went in as two items. The fix is to give each integer a single spelling. Drop the leading zeros from every run before it goes into the set.

<figure data-figure="strip-zeros"></figure>

One case needs care. A run that is all zeros is the integer 0. Keep its last digit, so that 0 is left and counted.

<figure data-figure="all-zeros"></figure>

### Why it is correct

Each run is read to its end before the next one starts, so every digit is in exactly one run. A run can end at a letter or at the end of the word, and the loop stops at either.

Dropping leading zeros never changes a value. Once they are gone, two runs with the same value are the same text, and two with different values are not. So the set holds one item for each different integer.

Only leading zeros may go. In `10a1a100`, dropping every zero turns all three runs into 1, and the count is 1 instead of 3.

The runs stay as text all the way. A run may be hundreds of digits long, and turning it into a 64-bit integer would overflow. Text has no such limit.

### Cost

Each character is read a few times: to find the run, to drop its zeros and to add it to the set. That is O(n) time on average, for `n` characters. The set may hold every run, so it takes O(n) space.

The set in the Python, Java and JavaScript code finds an item by a number worked out from its text. It is called a hash set. The C++ code uses a set that stays sorted, which costs a few more comparisons for each run.
