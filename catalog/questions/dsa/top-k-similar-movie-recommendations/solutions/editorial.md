## Look up the list and slice it

The title sounds like a ranking problem: score every movie, then pick the best `k`. Here that work is already done. Each movie comes with its list of similar movies, in the order to show them. What is left is to find one list, and to stop at the right moment.

Start with the plainest way. Go to the clicked movie's list and copy its movies one at a time, from the front. Stop when you have `k` of them, or when the list ends.

That reads at most `k` movies, and every movie it reads is in the answer. So there is no waste to remove, and no faster method to look for. A slice does the same copying in one line.

### Find the list

Movies are numbered from 0, and the list for movie `i` is at position `i` of `similar`. So `similar[clicked]` is the list we want. It takes one lookup, however many movies there are.

### Find where to stop

Think of `k` as a number of empty places. The list's movies take them from the left. One of two things runs out first.

In the first example the places do. Watch the third movie: it has no place under it.

<figure data-figure="more-than-k"></figure>

In the second example the movies do. Watch the crossed places: no movie is left for them.

<figure data-figure="fewer-than-k"></figure>

Both cases are one rule: copy `min(k, length of the list)` movies. The rule also covers the two smallest cases. If the list is empty or `k` is 0, the smaller number is 0, and the answer is an empty list.

In Python and JavaScript the slice follows this rule by itself. `similar[clicked][:k]` stops at the end of a short list without an error. C++ and Java do not check for you, so their code works out the smaller number first.

### Why it's correct

The copy starts at the front and skips nothing, so the movies come back in the list's order. It stops at `k`, so there are never too many. It stops earlier only when the list has ended, so there are never too few.

### Ways to get it wrong

**Reading `k` positions without checking.** This works until a list is shorter than `k`. The picture below shows it on the second example. Python and Java crash at that read. In JavaScript it gives `undefined`, and in C++ it reads memory that isn't part of the list.

<figure data-figure="past-the-end"></figure>

**Sorting the list.** Its order is the answer's order. Sorted, the first example's list becomes 2, 4, 9, and the answer would be `[2, 4]` instead of `[9, 4]`.

**Removing repeats.** A list may name a movie twice, and the statement keeps both. For the list `[2, 2, 2, 1]` and `k = 3`, the answer is `[2, 2, 2]`.

### Cost

The lookup takes constant time, and the slice copies at most `k` movies. That is O(k) time and O(k) space for the answer. When the list is shorter than `k`, only its own length counts.
