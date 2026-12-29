## Add one through every column

Flipping the bits is easy: each one changes on its own. Adding one is harder, because it can change one bit or all of them.

Add it the way you add on paper. Start at the last place, on the right, and move left. A place holds only 0 or 1. So when a place adds up to 2, write 0 there and take 1 to the next place on the left. That 1 is called the carry.

The one we have to add can be the first carry. Then every column follows the same rule. Flip the bit, add the carry, write `total % 2`, and carry `total // 2`.

The picture below runs this on 0110. Watch the row of carries. What happens once a carry of 0 appears?

<figure data-figure="every-column"></figure>

The answer is right, but two things are wasteful. After the carry becomes 0, every column only copies its flipped bit. And the code builds the answer by putting each digit at the front of a string. That can copy the whole string every time.

With n bits, that is up to n copies of up to n characters: O(n²) time. The strings take O(n) space. For 20 bits this is fast enough, but we can do less work.

## Flip the bits, then add one with carry

Adding one only changes bits until it meets a 0. A 1 can't hold the one, so it becomes 0 and passes a one to the left. A 0 can hold it, so it becomes 1. Nothing is passed on, and every bit further left stays as it is.

So flip all the bits first. The answer starts as a copy of them. Then walk through the answer from the right end. Turn each 1 into 0, and stop at the first 0, which becomes 1.

The picture below runs this on 0110 again. The bits are already flipped at the start. Watch where the walk stops, and which bits it never visits.

<figure data-figure="stop-early"></figure>

### When there is no 0

If `s` is all zeros, every flipped bit is 1. No bit can take the one, so it is passed off the left end. The answer must keep its length, so that one is dropped.

The picture below shows this on 0000. In the code, `i` ends at -1. The check `i >= 0` then skips the last write.

<figure data-figure="dropped-one"></figure>

### Why it is right

The walk does the same addition as before, but leaves out the columns whose carry is 0. Those columns write their flipped bit unchanged, and the copy already holds it.

There is a neat way to see the result. The 1s at the end of the flipped bits were 0s in `s`, and they turn back into 0s. The 0 that takes the one was a 1 in `s`, and it turns back into 1. So the answer matches `s` from its last 1 to the end, and every bit before that is flipped. In 0110, the last two bits, 10, stay the same.

### The traps

Turning the bits into a number, adding one and printing it can go wrong at the front. On `zeros-short`, 000 flips to 111, and adding one gives 1000. That is four bits, not three.

Passing the one along only once is another slip. In `example-2`, 1000 flips to 0111, and the one has to pass three places before a 0 takes it.

### The cost

Flipping visits each of the n bits once. The walk visits each bit at most once more. So the time is O(n). The flipped bits and the answer take O(n) space. The code keeps them apart so you can compare them; one list would do.
