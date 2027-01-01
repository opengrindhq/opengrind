## Halve the middle value

Finding the runs is easy. The hard part is the word "exactly": half of an odd number is not an integer, and code can lose that fraction without a warning.

A run is settled by its own three values. So look at each run once and apply the rule as it is written. Add the first and third values, which we'll call the ends. Work out half of the middle. Count the run if the two are equal.

A run that starts at position `i` also uses `i + 1` and `i + 2`. So the last start is `n - 3`, where `n` is the length of the list.

The picture below checks the three runs of the first example. Both results sit under the middle value of their run. Watch the last run, where half of 3 is 1.5.

<figure data-figure="halve"></figure>

The ends are integers, so their sum is an integer too. It can never equal 1.5, and a run with an odd middle never counts. That is what the question asks for.

### The trap

This only works if the half keeps its fraction. In Java and C++, `3 / 2` is `1`, and so is `3 // 2` in Python. On `nums = [1, 3, 0]` the ends add up to 1, so that code counts the run. The answer is 0.

### Cost

There are `n - 2` runs, and each takes the same few sums. That is O(n) time. Only a few numbers are stored, so it is O(1) space. This can't be made faster in any way that matters, because every value has to be read. But it can be made safer.

## Double the ends instead

The fraction comes from cutting the middle in half. So don't cut it. If the ends add up to half of the middle, then two times that sum is the whole middle. The reverse is true as well, so both checks accept the same runs.

Now every number is an integer. The test is `2 * (first + third) == middle`.

The picture below walks the same three runs. This time the middle stays as it is, and the sum of the ends is doubled to meet it. Watch the last run again.

<figure data-figure="double"></figure>

### Why it's correct

Every start from 0 to `n - 3` is checked once, so no run is missed or counted twice. Doubling both sides of an equality never changes whether it holds.

Odd middles need no special case. Two times an integer is always even, so it never equals an odd number. This holds for negative values too. On `nums = [-1, -3, 0]` the ends add up to -1, and doubled that is -2, not -3.

An extra check for odd numbers is easy to get wrong here. In Java, C++ and JavaScript, `-3 % 2` is `-1`, so a test for `middle % 2 == 1` misses it.

### Cost

It is still one check for each of the `n - 2` runs: O(n) time and O(1) space. The same three places slide along the list one step at a time, which is called a fixed-size sliding window.
