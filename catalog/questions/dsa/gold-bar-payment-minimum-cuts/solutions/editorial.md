## Pay one day at a time

One cut per day is enough, but it is far too many. The worker can give pieces back, so a piece can be used on many days. The hard part is choosing sizes that get the most from each piece.

Go through the days in order, and make a new piece only when you have to. On each day, try to pay with the pieces you have. If they can't, one more piece is needed today.

How large should it be? It has to be part of today's payment, so it can't be larger than today's total. Make it exactly that large, or take whatever is left of the bar if that is less.

The picture below pays for the first example, 7 days. Watch the grid: each paid day fills one column with the pieces the worker holds.

<figure data-figure="day-by-day"></figure>

Three pieces come out: 1, 2 and 4. Cutting a bar into three pieces takes two cuts, so the answer is 2. The count of cuts is always one less than the count of pieces.

Trying the newest piece first always finds a payment when there is one. If the newest piece fits in the day's total, the older pieces can pay the rest. If it doesn't fit, they pay the whole day.

This visits every day and tries every piece on it. The number of pieces grows like the logarithm of `days`, so it is O(days log days) time and O(log days) space. A billion days is too slow.

## Double the pieces until they cover every day

In that picture, a new piece was made only on days 1, 2 and 4. The days between them told us nothing new. So skip them, and keep one number: `top`, the last day the pieces can pay.

Suppose the pieces pay every day from 1 to `top`. The next piece can be `top + 1` shares. Alone it pays day `top + 1`. Together with the earlier pieces it pays every day after that, up to `2 × top + 1`.

The picture below does this for 10 days. Compare the two rows of days: the new piece starts to help on the day right after the earlier pieces stop, until the bar runs out.

<figure data-figure="reach"></figure>

With 1, 2 and 4 shares taken, only 3 are left of the 10. So the last piece is 3, not 8. Its days overlap days already covered, and that does no harm.

The sizes 1, 2, 4, 8 are the powers of two. Choosing which of them to hand over is writing the day in binary.

### Why fewer cuts can't work

Put the pieces of any valid cutting in order of size. Say the smaller ones add up to `top`. The next piece can't be larger than `top + 1`, or nothing could pay day `top + 1`. So each piece can take the total from `top` to `2 × top + 1` at most.

That gives at most 1, 3, 7, 15 days for 1, 2, 3, 4 pieces. Our pieces reach those limits, so no cutting with fewer pieces covers more days.

The trap is counting cuts as if they were pieces. For 3 days, doubling once per cut until you reach 3 gives 2 cuts. But one cut makes two pieces, 1 and 2, and they pay all three days.

### Cost

Each pass makes one piece and about doubles `top`. A billion days take 30 passes, so this is O(log days) time. It keeps two numbers, so it is O(1) space.
