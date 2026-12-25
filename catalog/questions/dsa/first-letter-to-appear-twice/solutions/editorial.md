## Compare each letter with the ones before it

Several letters may appear twice. We want the one whose second occurrence comes first, and that need not be the letter that starts first. In `qweewq`, `q` starts first, but `e` is first to appear again.

So take the letters from left to right, and ask of each one: is it a second occurrence? The simplest way to find out is to compare it with every earlier letter. The first match is the answer.

The picture below walks `qweewq`. The grid has a row for each letter and a blank cell for each earlier letter. Each step compares one pair.

<figure data-figure="compare-earlier"></figure>

It is correct because we go in order. When a letter matches, every letter before it has already been compared and matched nothing.

The cost grows with the square of the letters read: O(n²) time and O(1) space. Here it stays small. Only 26 different letters exist, so the 27th letter must match an earlier one. That is at most 351 comparisons, however long `s` is.

## One pass that remembers the letters

Above, a letter is compared with the earlier ones one at a time. But it doesn't need to know where its match is, only whether there is one.

A set answers that in one lookup. It holds each letter we have passed. For each letter of `s`:

1. If it is in the set, return it.
2. If not, add it to the set and move on.

The picture below runs this on `qweewq` again. Watch the grid: one lookup now crosses out every pair in a row.

<figure data-figure="ask-once"></figure>

A set that finds its entries by a number worked out from each one is called a hash set. With only 26 letters, 26 true-or-false marks do the same job, one per letter. The Java code does that.

### Why the first match is the answer

A letter is in the set only if it appeared earlier, so a match is never a first occurrence. Every letter before it asked too, and none was in the set. So no second occurrence was missed, and any later one has a larger index.

Ask first, then add. A letter added before it asks finds itself, so `kmpm` would return `k`. The first example catches it.

### Why counting first goes wrong

A tempting idea is to count every letter, then return the first one in the string with a count of two or more. The picture below runs it on `abccba`, the test `early-repeat-trap`. The finished counts no longer say which letter reached two first, so it returns `a`, not `c`.

<figure data-figure="counts-forget"></figure>

Returning the letter with the highest count fails too. In `eebbb`, `b` appears three times, but `e` has its second occurrence at index 1. The test `triple-repeat-trap` catches it.

### Cost

Each letter takes one lookup and at most one add, constant time on average. That is O(n) time, and never more than 27 letters read. The set holds at most 26 letters, so it is O(1) space.

With so few letters, the saving is small: at most 27 lookups in place of 351 comparisons. It matters when there are many more possible characters.
