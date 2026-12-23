## Count each value

More than one value can pass a third, or none can. Seeing a value once tells you nothing about how often it appears.

The simplest way is to count. Take each different value, read the whole list, and count its copies. Test `3 × count > n` instead of dividing, so there is no rounding to get wrong.

The picture below does this on the fourth example. Each row is one full read of the list.

<figure data-figure="count-all"></figure>

This is correct, because the test is exactly what the question asks. But a list of 50,000 different values needs 50,000 full reads. That is O(n²) time, and O(n) space for the set of different values.

## Sort, then scan runs

Sorting puts equal values side by side. So each value becomes one unbroken run, and the length of the run is its count.

Start at the first place and walk to the end of the run. Test its length, then jump to the next run.

<figure data-figure="runs"></figure>

No copy sits outside its run, so one walk settles every value. The sort takes O(n log n) time, and the sorted copy takes O(n) space.

## Count with a map

Sorting only served to bring the copies together. A hash map, which stores a count under each value, does that without sorting.

Read the list once and add 1 to the entry of each value. Then keep the values whose count passes the test.

<figure data-figure="tally"></figure>

This takes O(n) time. But a list of all different values fills the map with `n` entries, so it takes O(n) space.

## Two candidates and votes

The map remembers every value, but most of them can't be answers. Can we drop values as we read?

We can, if three different values leave together. Such a trio holds at most one copy of any value. Each trio also uses three places, so at most `n / 3` trios fit into the list. A value with more than `n / 3` copies has more copies than there are trios. One copy is always left.

<figure data-figure="trios"></figure>

So we only need the values that haven't left in a trio. At most two different values can be waiting, because a third would complete a trio. Keep these two as candidates, each with its votes: the number of its copies still waiting. For each value read:

- If it matches a candidate, that candidate gets a vote.
- If it matches none and a candidate has no votes, it takes that place with one vote.
- If it matches none and both have votes, a trio leaves. Take one vote from each.

The picture below runs this on the fourth example. Crossed columns are the trios. Watch the first guess, 1, lose its place.

<figure data-figure="vote"></figure>

This is the Boyer-Moore majority vote, extended to two candidates.

The vote rules out every other value, but it doesn't prove the two that remain. So count both in a second read.

<figure data-figure="confirm"></figure>

### Why it's correct

Every value read either left in a trio or is a waiting vote. Trios can't use up a value above a third, so it still has a vote at the end. That makes it one of the two candidates, and the second count confirms it.

Three mistakes break this:

- **Keeping one candidate.** On `[1, 2, 1, 2, 3, 1, 2]` both 1 and 2 pass, but one candidate returns only 2.
- **Skipping the second count.** In the picture, 4 ends with a vote but fills only two of eight places.
- **Filling an empty place before looking for a match.** On `[1, 3, 2, 3]` the last 3 would take the first place while the second still holds 3. The answer would list 3 twice.

### Cost

There is one read for the vote and one for each candidate's count, so this takes O(n) time. It stores two candidates and two votes, so it takes O(1) extra space.
