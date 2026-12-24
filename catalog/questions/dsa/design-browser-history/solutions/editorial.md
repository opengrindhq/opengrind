## Copy the kept pages on each visit

Going back doesn't erase the pages you leave: `forward` can still reach them. A visit does erase them. So the tab must remember pages on both sides of the current one, and lose one side at a visit.

Keep the pages in a list, in the order they were visited, and `pos`, the place of the current page. `back` and `forward` only change `pos`, stopping at either end of the list.

A visit builds a new list. It copies every page up to `pos` and adds the new page after them. The pages ahead aren't copied, so they are gone. The picture below runs the four visits of the fourth example. Watch how many pages are copied.

<figure data-figure="copying"></figure>

This is correct, but a visit copies every page it keeps. That is O(n) time per visit, for `n` pages in the list. A run of `n` visits makes about n²/2 copies. `back` and `forward` take O(1) time, and the list takes O(n) space.

## Two stacks

A visit never changes the pages behind, so there is no need to copy them. It only has to add one page and drop the pages ahead.

Keep the current page on its own. Put the pages behind it on one stack and the pages ahead on another, each with the nearest page on top. A visit pushes the current page onto `behind` and empties `ahead`.

`back` moves one page across for every step: the current page goes on `ahead`, and the top of `behind` becomes current. `forward` does the reverse. The picture below runs the whole fourth example.

<figure data-figure="two-stacks"></figure>

A visit is now O(1). But `back` and `forward` take O(steps) time, because each step moves a page. That is at most 100 moves here, so it is fast enough. The two stacks take O(n) space.

## List with a position

Look at what those moves achieve. Going back and forward never changes the order of the pages. It only changes which one you are on.

So leave the pages in one list and move only `pos`, as in the first approach. The change is in the visit. The pages to keep are already in place at the front, so cut off the rest and add the new page at the end.

The picture below runs the same calls. Watch `visit(mail.io)`, which cuts two pages, and `back(5)`, which stops at the first.

<figure data-figure="marker"></figure>

### Why it's correct

After every call, the list holds the pages the tab can still reach, in order, and `pos` is the current one. A visit is the only call that makes pages unreachable, and it cuts exactly those. The other two calls change nothing but `pos`, so their answer is one lookup.

The cut is easy to forget. The version below adds the new page after `pos` but leaves the old pages after it. Watch the last `forward`.

<figure data-figure="insert-trap"></figure>

Both ends need a stop, too. Visit two pages, then call `back(3)`. Without the stop, `pos` becomes 2 − 3 = −1. Python reads that as the last page and returns `b.io` instead of `h.io`. Other languages fail or read outside the list.

### Cost

`back` and `forward` are O(1): one sum, one limit, one lookup.

One visit may cut many pages. But each page is added once and cut at most once, so all the cuts together can't outnumber the visits. That makes a visit O(1) on average over any run of calls, which is called amortized O(1). The list takes O(n) space.
