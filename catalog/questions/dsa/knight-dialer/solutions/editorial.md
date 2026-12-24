## Build every number

Each digit offers only two or three jumps, except 5, which has none. The trouble is that the choices multiply: there are 10 numbers of length 1, but already 14,912 of length 10.

The simplest way is to build them all. Start with the ten numbers of length 1. A number can only grow by a digit one jump away from its last digit. So keep the numbers in ten lists, one for each last digit.

To fill the list for 1, ask where a jump to 1 can come from. Only 6 and 8 are one jump away. So take every number that ended on 6 or 8, and put a 1 after it.

The picture below builds every number of length 3. Watch the orange rows, and the "how many" column.

<figure data-figure="lists"></figure>

It is correct, because every number is built once, from the number one digit shorter. But a digit has up to three jumps, so the lists can grow up to three times longer with each jump. Copying `n` digits each time, that is at most O(n · 3^n) time and space. For length 5000 it never finishes.

## Count the numbers that end on each digit

Look at the last step of that picture again. Three numbers ended on 6 and two ended on 8, so five end on 1. We needed how many there were, never which ones.

So throw the numbers away and keep ten counts: how many numbers end on each digit. At length 1, every count is 1. For each jump, a digit's new count is the sum of the old counts of the digits one jump away.

The picture below runs this for `n = 4`. Two of the ten sums are coloured. The blue boxes on the left add up to the blue box on the right, and so do the orange ones. Watch 5: no jump reaches it, so it stays at 0 after the first jump.

<figure data-figure="jumps"></figure>

This is dynamic programming: the counts for each length are worked out only from the counts one length shorter.

### Why it is correct

A longer number ending on 1 has a 6 or an 8 just before the 1. Take the 1 off, and what is left was counted exactly once, under that 6 or 8. So the sum misses nothing and counts nothing twice. At the end each number has one last digit, so the ten counts add up to the answer.

The counts get huge, so take each sum modulo 10^9 + 7. Remainders add up like the numbers themselves, so the final remainder is right.

Three slips break it:

- **Jumping `n` times.** The first digit needs no jump, so there are `n - 1`. For `n = 1` the answer is 10, not 20.
- **Writing over counts still being read.** Fill a second list. If 0 is updated first, 4 would add the new count of 0 to old ones. For `n = 2` that already gives the wrong answer.
- **Using 10^9 as the modulus.** Small lengths still pass. Length 25 doesn't.

### Cost

Each jump makes 20 additions in all, whatever `n` is. So the time is O(n). Two lists of ten counts are kept, so the space is O(1).
