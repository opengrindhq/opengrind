## Place the cuts one mark at a time

A cut from the centre to the edge is half as long as one straight across. The hard part is knowing when a cut may run all the way.

Put `n` marks on the edge, evenly spaced, and number them from 0. In equal slices, every border between two slices runs from the centre to one of these marks. So for two slices or more, there are `n` borders to cut.

Go round the marks in order. If a cut has already reached a mark, skip it. If not, make a new cut there. Then look half a turn further on, which is `n / 2` marks away. If there is a mark there, run the cut straight across and it makes that border too.

The picture below does this for six slices. Watch what the first three cuts do for marks 3, 4 and 5.

<figure data-figure="rim-even"></figure>

Now five slices. Watch the far side of each cut.

<figure data-figure="rim-odd"></figure>

Each crossed ring is the middle of a slice. A cut that went on to it would split that slice in two. So each of these cuts has to stop at the centre.

This is correct, because every border gets cut and no cut is made for a border that has one. It looks at each mark once, so it takes O(n) time. The list of reached marks takes O(n) space.

## Halve even counts, cut each slice for odd counts

Look at the two runs again. With six marks, every cut ran straight across. With five, none did. The marks are evenly spaced, so what is true for one mark is true for all of them.

So we don't need to go round the marks. We only need to know whether `n / 2` is a whole number.

<figure data-figure="half-turn"></figure>

That gives three cases:

- `n` is 1: the circle is already one slice, so the answer is 0.
- `n` is even: every cut makes two borders, so the answer is `n / 2`.
- `n` is odd and more than 1: every cut makes one border, so the answer is `n`.

### Why no plan is better

There are `n` borders, and a cut has only two ends, so it makes two borders at most. That means at least `n / 2` cuts, which is what the even case uses. For an odd count, no two marks face each other. Each cut makes one border at most, so `n` cuts are needed.

Halving every count is the easy mistake. For `n = 7` it gives 3. But three cuts make six slices at most, and the answer is 7.

The other mistake is to forget `n = 1`. It is odd, so the odd rule would return 1. One cut from the centre to the edge leaves the circle in one piece, so it is a wasted cut.

### Cost

Two checks and at most one division, whatever `n` is. That is O(1) time and O(1) space.
