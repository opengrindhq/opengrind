## Pattern

Check that a supply covers a demand, where each item in the supply can be used once. Keep how many copies of each value are left.

## Key insight

Each value of `arr2` needs a copy of its own in `arr1`. Which copy it takes doesn't matter, only how many are left. So count the copies in `arr1`, take one off for each value of `arr2`, and stop when a value is needed and its count is zero.

## Questions that lead there

1. Show `question`. How would you check one value of `arr2` against `arr1`?
2. Once a copy in `arr1` has been matched, what has to happen to it?
3. Show `remove`, then step through it. What does the third 1 find, and why?
4. In that picture, how much of the pool can one value make you look at? What does that cost for two lists of 100,000 values?
5. Does it matter which 1 you take? So what do you really need to know about each value?
6. Show `spend`, then step through it. What does a count say while `arr2` is being read? What does zero mean?
7. When a count is zero, why is it safe to stop without reading the rest of `arr2`?
8. Show `leftovers`, then step through it. When can you say true? Does the 9 left over matter?
9. Would it be enough to ask whether each value is somewhere in `arr1`? Show `only-exists`, then step through it. What did the set forget?

## Traps

- **Only asking whether the value is there.** Ask: "What happens when a value is needed three times?" Let them run `repeat-needed`.
- **Requiring equal counts.** Ask: "May arr1 hold values that arr2 never uses?" Let them run `equal-counts-extra`.
- **Checking the count but never taking one off.** Ask: "What stops one copy from matching every repeat?" Let them run `all-equal-no`.
- **Rejecting the last copy.** Taking one off and then failing at zero refuses a copy that was there to take. Ask what a count of one allows. Let them run `single-match`.

## Prerequisites

- Reading a list in one pass.
- Using a map from keys to counts.
