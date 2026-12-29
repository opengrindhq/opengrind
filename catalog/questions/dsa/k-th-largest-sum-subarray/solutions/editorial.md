## Add up every run from scratch

The numbers can be negative, so a longer run may have a smaller sum. Nothing in the list says which run comes in place `k`.

The simplest way is to make every sum. A run is fixed by where it starts and where it ends. Take each start with each end, and add up everything in between.

The picture below does this for `[5, -2, 3]`. The left grid has a cell for every run. The right grid counts the elements added to fill it.

<figure data-figure="from-scratch"></figure>

With every sum in a list, sort it and count `k` places from the largest. No run is skipped, so this is correct.

The waste is in the right grid. Six runs took ten additions, because each longer run added its first elements again. For 100 elements, 5,050 runs take 171,700 additions. That is O(n³) time and O(n²) space for the list.

## Keep a running total, then sort

**A run that is one element longer has the same sum plus that element.** So don't start again. Fix the start, keep the total, and add one element each time the end moves.

The picture below runs this on the same list, with `k = 4`. Watch the grid: each new sum, in blue, grows from the orange one on its left. Then watch the list as it is sorted, and the brace that counts four places from the largest.

<figure data-figure="running-total"></figure>

The list is sorted smallest first, so the largest sum is at the last index, `len(sums) - 1`. The `k`-th largest is at `len(sums) - k`.

### Why it is correct

Each start is paired with each end from that start on, so every run gives exactly one sum. Sorting only changes the order. So the sum at that index has `k - 1` sums after it, none of them smaller.

Equal sums need no special care. In the picture, 3 came from two different runs, and it fills both the third and the fourth place.

### The trap: keeping each sum once

It is tempting to collect the sums in a set, a collection that holds each value once. That removes places that should count. The picture below tries it on `[1, -1, 1]` with `k = 2`.

<figure data-figure="repeats-dropped"></figure>

Two more slips:

- **Counting from the small end.** On `[4, -2, 6]` with `k = 6`, the answer is the smallest sum, -2. Reading index `k - 1` returns the largest, 8.
- **Sorting numbers as text.** JavaScript's `sort()` does this unless you give it a compare function. For `[1, 2, 3, 4, 5, 6]` it would put 15 before 2.

### Cost

A list of `n` elements has n(n + 1)/2 runs. Each sum takes one addition, so making them all is O(n²) time. Sorting that many sums takes O(n² log n), which is the larger part. The list takes O(n²) space.

With at most 100 elements that is only 5,050 sums, so there is no need for anything cleverer.
