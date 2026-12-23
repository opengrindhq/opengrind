## Sort everything, then take the middle

Each list is sorted, but the middle of all the numbers could be in either one. Knowing the middle of each list doesn't tell you where.

The simplest way is to join the lists, sort the result and read the middle. An even count has two middle numbers, so average them.

<figure data-figure="sort-all"></figure>

This is correct, and quick at 2,000 numbers. It takes O((m+n) log(m+n)) time and O(m+n) space. But the question asks for O(log(m+n)), so we can't even read every number once.

Look at what the sort was for. We used only the numbers on either side of the middle.

## Search for the cut in the shorter list

Think of the sorted numbers as a left half and a right half. If we know which numbers are in each half, the median sits where they meet. Their order inside a half doesn't matter.

The left half takes the smallest numbers. Each list is sorted, so its share comes from its front. So we only need to know how many to take from each list, and two comparisons tell us whether a choice is right.

<figure data-figure="halves"></figure>

The size of the left half is fixed. Once we choose how many come from `nums1`, the rest must come from `nums2`. So there is one number to find. Call it `i`.

When a choice is wrong, the failed check says which way to move. Say a number taken from `nums1` is bigger than one left behind in `nums2`. Then we took too many from `nums1`. Taking more can't help, because that same pair stays in the wrong order.

So one failed check rules out a whole side of the choices. Try the middle choice each time, and at least half of them go. This is binary search, on where to cut the list.

The table below holds every choice for the same eight numbers. Watch the arrow at each step, and which rows it crosses out.

<figure data-figure="search"></figure>

Taking 0 from `nums1` leaves no number on its left side. There is nothing to compare, so that check passes. The code uses minus infinity for a missing left number and infinity for a missing right one.

The first example shows the two cases left: an odd count, and a cut at the end of a list. It also starts with a swap, so that `nums1` is always the shorter list.

<figure data-figure="odd-count"></figure>

### Why it always finds the cut

The true halves of the sorted numbers are one of the choices, so a right one exists. Each step crosses out only choices that keep a pair in the wrong order. So the right one is never crossed out, and the search must reach it.

### Three traps

Search the shorter list. The longer one may hold more numbers than the left half needs, and then the other list's share would be negative.

Allow equal numbers across the cut by comparing with `<=`. In `repeated-values` every number is 2, and a strict `<` rejects every cut.

Average the two middle numbers only when the count is even. Returning just the lower one fails `even-pair-middle`.

### Cost

Each step does a few comparisons and at least halves the choices left. There are at most `min(m, n) + 1` choices, so time is O(log(min(m, n))). A list of 1,000 numbers needs at most 10 steps. Only a few numbers are kept, so space is O(1).
