## Walk the bits

It's easy to say what we want: the nearest number on each side with the same count of 1s. The hard part is that it can be far away.

The simplest way is to count. Go up from `n` one number at a time until the count of 1s matches, then do the same going down. For 10 that takes two steps up and one step down. For 805306368, whose only 1s are its top two bits, it takes about 268 million steps up and 134 million down.

But `n` and its neighbour differ in only a few digits. We can work out which ones.

### The next number

When two numbers are compared, the highest place where they differ decides. So a larger number turns some 0 of `n` into a 1. The lower that 0, the smaller the rise. To keep the count, a 1 on its right must turn into a 0.

So we want the lowest 0 that has a 1 on its right. The picture below finds it for 28, then asks what to do with the other 1s.

<figure data-figure="move-up"></figure>

One 1 moves up, and the rest drop to the right end. A loop could do that, but one addition does most of it. Adding the lowest 1 to `n` makes a carry, and the carry stops at exactly the 0 we want.

The picture below runs the code on 28. Watch the blue 1s: the addition wipes them out, and the later rows bring two of them back.

<figure data-figure="carry"></figure>

This trick is known as Gosper's hack. The shift is always 2, however many 1s are side by side. `r ^ n` holds the new 1 and every 1 the carry wiped out. The new 1 stands in for one of those, so exactly two are extra. The code shifts before it divides by `c`, but either order gives the same result.

### The previous number

Going down is the mirror image. Some 1 must turn into a 0, and the lowest one that works gives the smallest drop. This time the 1s on its right are packed as high as they go.

Which 1 can move? It needs an empty place on its right. So count the 1s from the right end, this one included. If they fit in the places on its right, it can move.

In 28 the lowest 1 just moves down one place, so the picture below uses 51. Its last two digits are 1s with no room.

<figure data-figure="move-down"></figure>

If no 1 has room, all the 1s already sit at the right end, as in 7, or 111. Nothing smaller has as many 1s, so `prev` stays -1.

### Why nothing closer is missed

Take the next number. Any larger number with the same count must raise a 0 that has a 1 on its right. We raise the lowest such 0, so any other choice changes a higher place and gives a larger number. Once that 0 is a 1, only the digits on its right are free. Putting the 1s in the lowest places makes them as small as possible. The previous number follows the same way, with 0s and 1s swapped, and the 1s packed high.

### A near miss

Moving the right 1 is half the job. The picture below runs a version that swaps one 1 with the 0 beside it and stops there, on `trap-nine`.

<figure data-figure="one-swap"></figure>

The same slip going up turns 28 into 44, when the answer is 35.

### Cost

The next number takes five lines of arithmetic. The previous one looks at each binary digit of `n` at most once, and `n` has about log n of them, never more than 30. So the time is O(log n). A few integers are stored, so the space is O(1).
