## Compare every pair

The two numbers that share the most digits can sit anywhere in their lists. Nothing about their positions tells us which two to compare.

The simplest way is to try them all. Line up one number from each list and count matching digits from the left. Stop at the first difference, or when either number runs out of digits. So 1254 and 1234 share only 12: the 4s match again, but they don't count.

The picture below does this for the first example, `arr1 = [12, 345]` and `arr2 = [1299, 3456]`. The grid has one box for each pair.

<figure data-figure="every-pair"></figure>

This is correct, because it checks each pair and keeps the largest count. One pair is quick: a number has at most nine digits. The trouble is how many pairs there are. Two lists of 50,000 numbers make 2.5 billion.

With n numbers in `arr1`, m in `arr2` and at most d digits each, the time is O(n · m · d). The space is O(1).

## Read each list once

Whatever a pair shares is a prefix of its `arr1` number. So we can write down all the prefixes in `arr1` first, and compare no pairs at all.

Take 345. Its prefixes are 345, 34 and 3. Dividing by ten drops the last digit, so each prefix leads to the next. Put them in a hash set, a collection that can tell in one step whether it holds a value.

The picture below fills the set.

<figure data-figure="store"></figure>

Now read `arr2`. For each number, look up its prefixes from the longest to the shortest. Stop at the first one in the set.

Watch the boxes below. Each lookup asks about the whole of `arr1` at once, so a miss rules out that prefix for good. A find makes the shorter prefixes not worth trying.

<figure data-figure="lookup"></figure>

The best length carries over to the next number. After finding 12, only prefixes of three digits or more are looked up.

### Why nothing is missed

The set holds a value exactly when some `arr1` number starts with it. So a find is a prefix that a real pair shares, and a miss is one that no pair shares.

We go from longest to shortest, so the first find is the most this number can share. The prefixes we skip are never longer than the best so far. If nothing is ever found, the best stays 0.

Three shortcuts break this:

- **Leaving single digits out of the set.** With `arr1 = [7, 40]` and `arr2 = [71]`, the only shared prefix is 7. The answer is 1, not 0.
- **Looking up only whole `arr2` numbers.** With `arr1 = [12]` and `arr2 = [1234]`, the set has no 1234. Its prefix 12 is there, and the answer is 2.
- **Stopping at the first pair that shares a digit.** With `arr1 = [5, 123]` and `arr2 = [5999, 123456]`, the first pair shares only the 5. A later pair shares 123.

### Cost

Each `arr1` number adds at most nine prefixes, and each `arr2` number needs at most nine lookups. At the limits that is at most 900,000 steps in place of 2.5 billion pairs.

Nine is a fixed limit, so the time is O(n + m) on average. The set holds at most nine entries for each `arr1` number, so the space is O(n).
