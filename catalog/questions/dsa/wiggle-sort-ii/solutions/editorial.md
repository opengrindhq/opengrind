## Sort a copy with bubble sort, then deal it out

Making a list go up and down is easy when every value is different. Equal values are the hard part, because two of them can never be neighbours.

Look at what each place needs. An even place must be smaller than its neighbours: call it a valley. An odd place must be larger: call it a peak. So the smaller half of the values should go to the valleys, and the larger half to the peaks.

Sorting tells us which value is in which half. We sort a copy, then write the values back into `nums`. With an odd length there is one more valley than peaks, so the smaller half gets the extra value.

The simplest sort is a bubble sort. Each pass swaps neighbours that are in the wrong order, which carries the largest value left to the end. The picture below runs it on `nums = [5, 3, 1, 3, 8, 3]`. Watch the grid: each blue cell is one comparison.

<figure data-figure="sort-copy"></figure>

The answer is right, but the sort is slow. A list of 50,000 values takes about 1.25 billion comparisons. That is O(n²) time, and O(n) space for the copy.

## Sort a copy, then deal each half largest first

The language's own sort does the same job in O(n log n) time. What is left is the order to deal each half in. That order decides whether equal values meet.

### Smallest first goes wrong

It feels natural to deal each half from its smallest value up. In the picture below, watch the bracket. It joins the places in the sorted copy that two neighbours in `nums` came from.

<figure data-figure="ascending-trap"></figure>

The middle value, 3, fills half the list. A peak and the valley after it came from only two places apart, so both could be a 3.

### Largest first is safe

Now deal each half from its largest value down. Every two neighbours come from places at least half the length apart in the copy, rounded down.

<figure data-figure="deal-out"></figure>

Suppose two neighbours were equal. The copy is sorted, so everything between them would be equal too. That makes one value fill more than half the list. With an even length, two of its copies must then touch in any order. The input always has an answer, so this can't happen.

An odd length has one exception. In `[1, 1, 2]`, the 1s fill more than half the list, one in every valley. Such a value is smaller than every peak, so it fills the whole smaller half and never meets its equal.

So each peak differs from the valleys beside it. It also comes from further right in the copy, so it is larger.

### Why not swap neighbours

It is tempting to skip the sort. Walk the list once and swap any two neighbours that break the pattern. The picture below tries it on the same list.

<figure data-figure="swap-trap"></figure>

With no equal values, that pass would be enough. Here a swap puts one 3 beside another, and swapping two equal values changes nothing.

### Cost

The sort takes O(n log n) time, and dealing the values out takes one pass. The copy takes O(n) space. We need it because writing into `nums` destroys values we haven't placed yet.
