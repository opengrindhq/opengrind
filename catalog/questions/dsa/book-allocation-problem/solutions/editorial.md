## Search over the page limit

Moving one split changes two students' totals at once. So you can't find the best split by fixing one student at a time.

The direct way tries every split. The first example has three, with largest totals 191, 157 and 113, so the answer is 113. But 30 books and 10 students already have about 10 million splits. Ten thousand books are far out of reach.

Choosing the split is hard, but checking a limit is easy. Suppose nobody may read more than some number of pages, the page limit. Give out the books in order. Keep adding books to one student until the next book would go over the limit, then start a new student with it.

The picture below does this for books of 10, 1 and 1 pages with 2 students, under a limit of 11 and then 10. Watch when the second student starts.

<figure data-figure="hand-out"></figure>

Filling each student as far as possible is safe. Stopping early only leaves more books for the students after. So no other split under this limit uses fewer students. Taking the most you can at each step like this is called greedy.

If a limit works, every bigger limit works too, because the same runs still fit. So the limits divide once: too small below, big enough above. One check in the middle settles a whole side.

Keep two limits, `lo` and `hi`, with the answer always between them. `lo` starts at the biggest book, because somebody has to read it. `hi` starts at the total, when one student reads everything. Then check the middle limit, `mid`.

- If `mid` works, drop every bigger limit. Move `hi` onto `mid`, which may be the answer.
- If `mid` needs too many students, drop it and every smaller limit. Move `lo` to `mid + 1`.

The picture below runs this on books of 10, 20, 30 and 40 pages with 2 students. Six checks settle 61 limits.

<figure data-figure="halve-limits"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why it's correct

A limit is dropped for one of two reasons: it is too small, or a smaller limit also works. The answer is neither, so it is never dropped. `mid` is always below `hi`, so the range shrinks until one limit is left.

A check may use fewer students than we have. That still works: cut any run of two or more books again, and no total grows. There is always one to cut, unless there are more students than books. No split exists then, so the code returns `-1` first.

### Two traps

A limit that needs exactly the given number of students works. The picture below asks for fewer, and goes wrong.

<figure data-figure="strict"></figure>

It is also tempting to share the total evenly. For books of 10, 1 and 1 with 2 students, the even share is 6. But a book can't be cut, and one student has to read all 10 pages.

### Cost

Each check is one pass over `n` books. The total, P, is at most a billion pages, so about 30 checks are enough. That is O(n log P) time. A check keeps only a count and one student's pages, so extra space is O(1).
