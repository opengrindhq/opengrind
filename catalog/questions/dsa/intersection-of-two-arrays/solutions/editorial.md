## Scan for each value

A value belongs in the answer if both lists hold it. But when we look at a value in one list, we can't tell whether the other list has it too.

The simplest way is to go and look. Take each value of `nums1` and compare it with `nums2` from the left. Stop at the first match, and add the value to the answer.

A value can repeat in `nums1`, so first check whether the answer already has it. If it does, skip it.

The picture below walks the fourth example, `nums1 = [4, 9, 4, 6]` and `nums2 = [9, 5, 9, 4]`. The grid has a row for each value of `nums1` and a column for each value of `nums2`. Each step works along one row.

<figure data-figure="scan-each"></figure>

This is correct, because every value of `nums1` is either found, already listed, or compared with all of `nums2`. But look at the last row. It took four comparisons to learn one thing: 6 isn't there.

Say the lists have `n` and `m` numbers, and share `k` different values. In the worst case, each of the `n` values is compared with all `m`. That is O(n × m) time, up to a million comparisons here. The answer takes O(k) space.

## Build a lookup set

Each scan asks the same kind of question: is this value in that list? A set answers that in about one step, however many values it holds. It keeps one copy of each value and finds it directly, without a scan.

So put all of `nums1` in a set. Then walk `nums2` once:

1. Ask the set whether it holds the value.
2. If it does, add the value to the answer.
3. If not, move on.

Make the answer a set too. Adding a value it already holds changes nothing, so repeats in `nums2` take care of themselves.

The picture below runs this on the same lists. This time each step settles a whole column. Watch the 5: one lookup crosses out the whole column, without comparing the 5 with any value of the first list. Then watch the second 9. The set holds it, but the answer already has it.

<figure data-figure="lookup"></figure>

A set that finds a value directly like this is called a hash set.

### Why it's correct

The set holds exactly the values of `nums1`. So a value of `nums2` that is in the set is in both lists, and one that isn't can't be shared. Every value of `nums2` gets asked about, so no shared value is missed.

The usual slip is to collect the answer in a plain list, with no check for repeats. On `nums1 = [5, 9, 5]` and `nums2 = [9, 5]`, keeping each value of `nums1` that `nums2` holds returns `[5, 9, 5]`. The answer has only one 5.

### Cost

Building the set takes one step per number of `nums1`, and the walk takes one lookup per number of `nums2`. A lookup takes constant time on average, so this is O(n + m) time.

The set holds at most the `n` values of `nums1`. The answer can't hold more than the set does. So it is O(n) space.
