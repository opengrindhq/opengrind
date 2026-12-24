## Scan from the smallest paper

Many papers can have few citations, and a few papers can have many. The h-index needs both numbers to be large at once: enough papers, with enough citations each.

The sorted list ties the two together. Stand at position `i`. There are `n - i` papers from there to the end, where `n` is the length of the list. The paper at `i` has the fewest citations of them. So if it has at least `n - i`, all of them do, and `h = n - i` works.

Check the positions from the left. The first one that passes has the most papers after it, so it gives the largest `h`. If none passes, the answer is 0.

The picture below walks `citations = [0, 1, 4, 5, 7, 8]`. The blue square is as wide as the papers left, and just as tall. Watch for the first paper that reaches the top of its square.

<figure data-figure="scan"></figure>

This is correct, and it uses O(1) space. But it may visit every paper, so it takes O(n) time. The question asks for logarithmic time.

## Binary search for the first paper that is enough

The scan learns something it never uses. When position 1 failed, position 0 had to fail too. It has no more citations, and it needs one more paper to reach a taller square.

It works the other way as well. Move right from a position that passes. The citations stay the same or rise, and the papers to the end drop by one. So the next position passes too.

<figure data-figure="one-switch"></figure>

The positions split once: first all the ones that fail, then all the ones that pass. We want the first that passes. So check the one in the middle:

- If it fails, everything before it fails as well. Rule out that whole side.
- If it passes, it may be the first. No later position can be.

Either way, about half of the positions go. This is binary search. In the picture below, watch the counts under the papers: each check crosses out a whole side.

<figure data-figure="halve"></figure>

### Reading off the answer

`lo` and `hi` meet on the first position that passes. The answer is not that position. It is the number of papers from there to the end, `n - lo`.

Sometimes no position passes. On `[0, 0, 0, 0]`, every paper has too few citations. That is why `hi` starts at `n`, just past the last paper. Then `lo` ends at `n`, and the answer is `n - n = 0`.

### Two traps

A paper with exactly as many citations as papers left does count. On `[3, 3, 3]`, all three papers have 3 citations, so `h` is 3. Asking for more than `n - mid` instead of at least `n - mid` gives 2.

The position is not the paper count. Comparing `citations[mid]` with `mid` looks at how many papers come before, not how many are left. On `[2, 4, 4, 4]` that gives 4, but only three papers have 4 citations. The answer is 3.

### Cost

Each check halves the positions left, so the search takes O(log n) time. A list of 100,000 papers needs at most 17 checks. Only a few variables are kept, so it uses O(1) space.
