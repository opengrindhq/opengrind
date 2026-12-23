## Pattern

Sort a copy, split it in the middle, and deal the two halves into alternating places, each from its largest value down.

## Key insight

Largest first, any two neighbours in the answer come from places about half the list apart in the sorted copy. For them to be equal, one value would have to fill more than half the list, and then no zigzag exists. The one exception is an odd length with the smallest value in every valley, and that value is never a peak.

## Questions that lead there

1. Show `question`. Which places have to be smaller than their neighbours, and which larger?
2. Which half of the values would you put in the even places? How would you find that half?
3. Show `sort-copy`, then step through it. What does each pass settle?
4. What does the grid say about a list of 50,000 values? What would you use in place of this sort?
5. The copy is sorted and split. In what order would you deal each half? Show `ascending-trap`, then step through it.
6. When the two 3s meet, how far apart were they in the copy?
7. How far apart must two places in the copy be, so that one repeated value can't fill both?
8. What changes if you deal each half from its largest value down? Show `deal-out`, then step through it.
9. If two neighbours were still equal, how many copies of that value would the list hold? Could such a list zigzag at all?
10. Could one pass of swaps do it without sorting? Show `swap-trap`, then step through it.

## Traps

- **Dealing each half smallest first.** Ask how close a peak and the valley after it were in the sorted copy. Let them run `median-pair`.
- **One pass of swaps.** Ask what a swap changes when the two neighbours are equal. Let them run `equal-middle`.
- **Splitting an odd length the wrong way.** Ask how many valleys a list of five has. Let them run `odd-five`.
- **Writing into the list while still reading from it.** Ask where the value that was at place 0 is now. Let them run `descending-run`.

## Prerequisites

- Sorting, and what a sorted copy tells you about small and large values.
- Even and odd indices.
