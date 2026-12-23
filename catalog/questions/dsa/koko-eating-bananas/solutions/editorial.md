## Try each speed from 1 upward

You are asked for a speed, but nothing in the list tells you what it is. You can only pick a speed and count the hours it takes.

Sharing the bananas evenly looks like a shortcut. In the fourth example, 20 bananas in 4 hours is 5 an hour. The picture below tries speed 5.

<figure data-figure="one-speed"></figure>

The even share fails because a heap's last hour can be partly wasted. So count each heap alone: divide it by the speed, and round up. The sum is the hours that speed needs.

Now try speed 1, then 2, then 3, and stop at the first one that fits. The picture below does this on the same example.

<figure data-figure="try-each"></figure>

This is correct, because every smaller speed was tried first. But the answer can be as large as the biggest heap. A heap can hold a billion bananas, and each try reads every heap. That is O(n × max(piles)) time and O(1) space.

## Binary search the speed

Eating faster never makes a heap take longer. So if one speed fits, every faster speed fits too. If one speed is too slow, every slower speed is too slow as well.

The picture below shows the hours at every speed. Watch where the columns first fit inside the orange band, the hours allowed.

<figure data-figure="one-block"></figure>

The speeds split once, into too slow and fast enough, and we want the first fast enough one. We don't need to work out all those columns. One try in the middle settles a whole side.

Keep two speeds, `low` and `high`, with the answer always between them. Start `low` at 1. Start `high` at the biggest heap: there every heap takes one hour, and `h` is never less than the number of heaps. Then try the middle speed, `mid`.

- If `mid` fits, every faster speed fits too, so none of them is the smallest. Move `high` onto `mid`, which may be the answer.
- If `mid` is too slow, so is every slower speed. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. The picture below runs this. A heap that reaches the orange band takes a second hour at speed `mid`. The crossed-out speeds never need another look.

<figure data-figure="halve-speeds"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A speed is crossed out for one of two reasons. It is too slow, or a smaller speed also fits. The smallest speed that fits is neither, so it is never crossed out. `mid` is always below `high`, so each try shrinks the range, and one speed is left at the end.

### Two traps

Rounding down gives away the last short hour. In `rounding-trap`, one heap of 5 must be finished in 1 hour. Rounded down, speed 3 seems to take 1 hour, so that version returns 3. The answer is 5.

The sum of the hours can also pass what 32 bits hold. Ten thousand heaps of a billion need 10 trillion hours at speed 1. Use a 64-bit sum in C++ and Java.

### Cost

Each try reads all n heaps, and each try halves the range. A range of a billion speeds needs about 30 tries. That is O(n log(max(piles))) time. Only a few numbers are kept, so space is O(1).
