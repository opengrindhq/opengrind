## Take each matched copy out

It is easy to see that a value is somewhere in `arr1`. It is harder to know whether an earlier value of `arr2` already used that copy.

So use the copies up as we go. Put `arr1` in a pool, and take a copy out each time `arr2` needs it.

1. Copy `arr1` into a list called `pool`.
2. For each value of `arr2`, look along the pool for a match.
3. If there is one, take it out. If there is none, return false.
4. If all of `arr2` is matched, return true.

The picture below runs this on `arr1 = [3, 1, 4, 1, 5]` and `arr2 = [1, 1, 1]`. Watch the third 1: both copies are gone by then.

<figure data-figure="remove"></figure>

This is correct, because a copy taken out can't be matched again. The search is the slow part. Say `arr1` has n values and `arr2` has m. Each value of `arr2` may look along the whole pool, so the time is O(n × m). At 100,000 values each, that can reach billions of looks. The pool takes O(n) space.

## Count the copies, then spend them

The search looks for one particular box in the pool. But one 1 is as good as another. We never need to know where a copy is, only how many are left.

So keep one count for each value instead of the pool.

1. Read `arr1`, and add one to the count of each value.
2. Read `arr2`. If a value's count is zero, return false.
3. Otherwise take one off that count and go on.
4. If `arr2` ends, return true.

The picture below runs this on the same two lists. Watch the count for 1 go up to two, down to zero, and then stop the run.

<figure data-figure="spend"></figure>

When every value has a copy, `arr2` is read to the end. The next picture shows `arr1 = [4, 4, 7, 9]` and `arr2 = [4, 4, 7]`. The 9 is left over, and that is fine.

<figure data-figure="leftovers"></figure>

### Why it is correct

At every moment, a value's count is how many of its copies are still unused. Above zero, there is a copy to take. At zero, every copy is used. A value `arr1` never had also counts as zero. No later value puts a copy back, so it is safe to stop there.

### The traps

It is tempting to put `arr1` in a set and ask only whether each value is there. The next picture does that on `arr1 = [3, 1, 4, 1, 5]` and `arr2 = [1, 1, 1]` again.

<figure data-figure="only-exists"></figure>

The same box says yes three times, but `arr1` has only two 1s. A set forgets how many copies there were.

The opposite mistake is to ask for equal counts in both lists. On the lists with the extra 9, that says false, and the answer is true. `arr2` only has to fit inside `arr1`.

### Cost

Each list is read once, with one look at one count for each value. That is O(n + m) time on average. There is at most one count for each different value of `arr1`, so the space is O(n).

The counts live in a hash map, which finds the number stored for a value in about one step. Keeping how many there are of each value is called a frequency count.
