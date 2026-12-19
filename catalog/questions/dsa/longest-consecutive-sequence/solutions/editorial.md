## Count up from every value

The values of a run can sit anywhere in the list, in any order. So the list's order tells you nothing, and you need a fast way to ask "is this number here?".

A set answers that in one lookup, on average. Put every value in it, and a repeated value is kept once. Then, from each value, count up: ask for the next number, and the next, until one is missing. Keep the longest count.

The picture below runs this on the first example, `nums = [8, 3, 9, 5, 4, 10, 6, 6]`. Each row is a value of the set, and each column a whole number. A dotted column is a number the list doesn't hold. Each step counts up from one row's value, turns each value it reaches blue, and stops at the red cell, the first number missing. Watch the blue cells pile up under each other.

<figure data-figure="every-value"></figure>

It is correct: the longest run is counted from its own lowest value, like every other. But the count from 3 reaches 4, 5 and 6, and then each of those counts the same values again. One run of 100,000 values costs about five billion lookups. That is O(n²) time, and O(n) space for the set.

## Sort, then scan

Sort the set's values. Each run's values then sit side by side, smallest first, and the set has already dropped the repeats. Walk once: a value one more than the last grows the run, and any other value starts a new run at 1. The picture below walks the same example.

<figure data-figure="sorted-scan"></figure>

The repeat matters here. Sort the list without the set, and the second 6 sits after the first. It is not one more than 6, so a careless scan starts again and cuts the run short. On `[1, 2, 2, 3]` the answer is 3, and the test `repeat-trap` catches the cut.

The sort costs O(n log n) time, and the sorted copy O(n) space. The question asks for O(n), so the sort has to go.

## Count only from run starts

Look again at the first grid. Every repeated count started at a value inside a run: 4 is inside the run from 3, so its count is the tail of that one. A value whose number just below is in the set is never where a run begins.

So, before counting from a value, ask the set for the number just below it, `before`. If it is there, skip the value. If it is missing, the value starts a run: count up from it, as in the first approach. The order the set hands out its values doesn't matter. A skipped value's run is counted when the loop reaches its start, before or after.

The picture below runs this on the same example. The purple cell is `before`. Watch the crossed values: one lookup each, and no count.

<figure data-figure="run-starts"></figure>

At the end, every value is blue exactly once. Each value belongs to one run, and each run is counted once, from its start. The answer is 4, from the run 3, 4, 5, 6.

### Why nothing is missed

The longest run has a lowest value, and the number below that value is not in the set. So the loop counts from it, all the way to the run's end, and the count is the run's full length.

Counting only from the smallest value of the whole list is a near miss. The longest run need not hold it: on `[10, 11, 12, 13, 14, 1, 2, 3]` the run from 1 has 3 values, but the run from 10 has 5. The test `start-not-smallest` catches it.

### Cost

Building the set takes O(n) time. Each value gets one lookup for the number below it. The counts together reach each value once, and each stops after one more lookup, at most one per run. So the total is O(n) time, with lookups at constant time on average. The set takes O(n) space.
