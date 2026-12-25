## Search every subset on each call

Listing the combinations is not the hard part. The hard part is to give them out one at a time, in order, and to know which one comes after the last.

The simplest class remembers only the last combination it returned. On each call it looks through every subset of the letters. It keeps those of the right size that come after the last one, and takes the smallest. If there is none, `has_next` is false.

The picture below runs the fourth example, one call at a time. Watch how much of the grid is searched again for each answer.

<figure data-figure="scan-again"></figure>

This is correct, because no subset is skipped. But 15 letters have 32,768 subsets, and building one takes up to 15 steps. That is O(2^n · n) time for each call, and there can be 10,000 calls. Only the last combination and the best one so far are stored, so the space is O(n).

## Build the whole list up front

Every call repeats the same search. How long would the full list of answers be? With 15 letters it is longest when we pick 7 or 8, and then it has 6,435 combinations. That is small enough to store.

So the constructor does all the work once. It saves every combination in a list, in dictionary order, and the calls only read from it.

### Walk from one combination to the following one

We could collect the subsets and sort them. But we can also produce them in order, with no sort. Think of each letter of the combination as a pick, a position in the string. The picks start as far left as they can.

The following combination in a dictionary shares as many first letters as it can with this one. So look from the right for the first pick that still has room to move. Move it one place right. Then put every pick after it straight behind it, as far left as possible.

A pick must leave room for the picks after it. With `n` letters and `k` picks, pick `i` can go no further than position `n - k + i`. The picture below gives each pick its own row, which ends there.

<figure data-figure="walk"></figure>

### Then the calls only read

The class keeps a number called `pos`, the place of the next combination to return. `next` reads that place and moves `pos` on. `has_next` compares `pos` with the length of the list.

The picture below runs the fourth example again.

<figure data-figure="read-calls"></figure>

### Why it's correct

Each step makes the smallest change that gives a bigger combination. The picks before the moved one stay the same. The moved pick goes up by one, and the picks after it are as small as they can be. So nothing fits between two neighbours in the list, and none is missed or repeated.

Save each combination before you look for the pick to move. A loop that saves only after it finds one drops the last combination. On `abcd` with one letter it never returns `d`.

It is also tempting to count through bit masks, numbers whose bits say which letters are in. That finds every combination, but in another order. The picture below shows it on `acegi` with three letters.

<figure data-figure="mask-order"></figure>

### Cost

Write C(n, k) for the number of ways to pick `k` letters from `n`. The constructor saves that many strings of `k` letters, so it takes O(C(n, k) · k) time and space. Finding and moving the picks costs at most `k` more for each one. Every call after that takes O(1) time.

With all 26 letters and 13 picks, the list would hold over 10 million strings. Then keep only the picks, and make one step of the walk on each `next`. A call takes O(k) time, and the picks need O(k) space.
