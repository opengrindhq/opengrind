## Copy the kept pages on each visit

Keep a list of pages and a position in it. On a visit, build a new list from the pages up to and including the position, then add the new page. Back and forward only move the position, clamped to the ends.

This is simple and correct. A visit copies the whole kept list, so it costs O(n) time for n pages, and the list takes O(n) space.

## Two stacks

Keep the current page, a stack of pages behind it, and a stack of pages ahead. A visit pushes the current page onto the behind stack and clears the ahead stack. Back and forward move pages one at a time between the stacks.

A visit costs O(1). Back or forward costs O(steps), which is at most 100 here, so it is fast enough.

## List with a position

Keep the pages in a list and a position in it. A visit cuts the list just after the position and appends the new page. Back and forward move the position, stopped at 0 and at the last index, and return the page there.

Walk through the first example. Start with `[pages.io]`, position 0. Visit `news.io`: the list is `[pages.io, news.io]`, position 1. Visit `shop.io`: `[pages.io, news.io, shop.io]`, position 2. Back 1 gives position 1, so `news.io`. Forward 1 gives position 2, so `shop.io`. Back 5 would reach -3, which stops at 0, so `pages.io`.

Each back and forward is O(1). A visit removes pages from the list, and each page is removed at most once, so visits cost O(1) on average over the whole session. Space is O(n).
