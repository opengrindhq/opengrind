## Check every substring

One more letter can push the number of odd letters up, and the next can bring it back down. So we can't stop early, whether a substring has too few or too many.

The simplest way is to check them all. Fix a start, then take in one letter at a time and count it. If its count turns odd, there is one more odd letter. If it turns even, there is one fewer.

The picture below runs this on `aabc` with `k = 2`. The grid has a cell for every substring. Watch the first row: the number goes 1, 0, 1, 2.

<figure data-figure="every-substring"></figure>

This is correct, because no substring is skipped. But 100,000 letters have about 5 billion substrings. That is O(n²) time and O(1) space, which is too slow.

## Count pairs of running sets

A substring is what is left when we take a front away from a longer front. The substring `ab` in the middle of `aabc` is the front `aab` without its first `a`. The picture below subtracts the counts.

<figure data-figure="two-fronts"></figure>

Odd minus odd is even, and so is even minus even. Only a letter that switched between odd and even leaves an odd count. So we don't need the counts, only which letters are odd in each front.

That gives the rule. A substring ending here has exactly `k` odd letters when the set of odd letters before it and the set now differ in exactly `k` letters.

There are only five letters. So we can list every set of `k` letters and switch each one in the set now. That gives every earlier set we want, at most 10 of them. We don't need to know where those sets were, only how many times each came up. So keep a table of counts.

For each letter of `s`, switch it in the running set. Look up the sets `k` letters away and add their counts to the answer. Then count the current set in the table.

In the picture below, the left grid keeps the odd letters after each front, in orange. A row of the right grid holds the substrings that start after that front. Compare the blue row, the set now, with each row above it. Exactly two differences turn the cell green.

<figure data-figure="running-sets"></figure>

Watch the second letter: no letter is odd again, so that set has now come up twice. The last letter collects both at once, for `aabc` and `bc`. The table shows only sets of `a`, `b` and `c`. The code also looks up sets with `d` or `e`, but those never came up here.

The code keeps each set in one number, with one bit for each letter. This is called a bitmask. XOR switches bits, so `cur ^ m` is the set now with the letters of `m` switched.

### Why nothing is missed

Every substring has one end and one front before it. When we reach that end, the front's set is already in the table. The table starts with the empty set counted once, for substrings that start at the first letter. Leave it out, and `a` with `k = 1` returns 0 instead of 1.

Look up first, then count the current set. The other order pairs each position with itself. With `k = 0` that counts an empty substring every time, so `ab` returns 2 instead of 0.

### Cost

The number of lookups for each letter is the number of ways to pick `k` letters out of five. That is 10 at most, when `k` is 2 or 3. So this is O(n) time. The table has 2⁵ = 32 counts, however long the string is, so it is O(1) space.

A string of 100,000 equal letters with `k = 0` gives 2,500,000,000, so the total needs 64 bits.
