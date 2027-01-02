## Test each GCD against every element

There are `N` positions to change and `M` values to put there. That makes `N × M` choices, and each one needs the GCD of a whole array.

So turn the question round. Don't pick a change and ask for its GCD. Pick a GCD, `d`, and ask whether one change can reach it.

**The element we change can become `d` itself. So `d` is possible when at least `N - 1` elements are already multiples of `d`.** With two or more elements left over, one change can't fix them.

Which values of `d` need a test?

- If we change an element, the new GCD divides the replacement. So `d` is at most `M`.
- With two or more elements, one stays unchanged, so `d` is at most the largest element.
- The untouched array has a GCD of its own. Smaller values of `d` can't help.

Start at the top of that range and walk down. The first `d` that works is the largest.

The picture below runs this on the first example. Each row divides all four elements by one `d`, and a green 0 means nothing is left over. Watch for a row with three zeros.

<figure data-figure="remainders"></figure>

This is correct, but every row visits every element. With `V` as the largest element, that is O(V · N) time. For 100,000 elements up to 100,000, it can reach 10 billion divisions. The remainders take O(N) space.

## Count the values, then jump through multiples

Most of those divisions leave something over. We only want the elements that are multiples of `d`, and we know which values those are: `d`, `2d`, `3d` and so on.

So count first. Go through the array once and store how many elements have each value. To test `d`, **jump straight to its multiples and add up their counts.** The sum is the number of elements `d` divides.

The picture below tests the same candidates on the same array. The blue cells replace a whole row of divisions.

<figure data-figure="jump-counts"></figure>

Candidates 6 and 5 fail. Candidate 4 finds 8, 12 and 20, so the 5 becomes a 4.

Sometimes no candidate works. Then the best choice is to change nothing, as in the fourth example below.

<figure data-figure="keep-array"></figure>

### Why it's correct

Say the walk stops at `d`. At most one element isn't a multiple of `d`, and `d` is at most `M`. Replacing that element with `d` gives a GCD of at least `d`.

Could the answer be larger? It would be larger than the untouched GCD, so it needs a replacement. Then it is at most `M`, and it divides the other `N - 1` elements. The walk would have stopped there first.

### Where it goes wrong

**Going above `M`.** In `[6, 12, 5]` with `M = 4`, the value 6 divides two of three elements. But the 5 can't become a 6. The answer is 3.

**Always using `M`.** In the same array, replacing the 5 with 4 gives a GCD of only 2.

**Forgetting the untouched array.** `[7, 7, 7]` with `M = 3` already has GCD 7. No replacement comes near it.

**One element.** Here the replacement is the whole array, so its GCD is the replacement. The answer is the larger of the element and `M`. For `[2]` with `M = 9`, that is 9, far above the largest element.

### Cost

Candidate `d` looks at about `V / d` counts. Added up over every candidate, `V + V/2 + V/3 + …` is about V log V. This is called a harmonic sum. For `V = 100,000` it is about 1.2 million lookups, against 10 billion divisions.

Counting takes one pass over the array, so each test case is O(V log V + N) time. The counts take O(V) space.
