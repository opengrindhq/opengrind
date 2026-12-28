## Try every larger number

It is easy to test whether a number's bits read the same both ways. What's hard is reaching the next one that does, because these binary palindromes get further apart as numbers grow.

The simplest way is to count up. Test `x + 1`, then `x + 2`, and stop at the first palindrome. Stop with `-1` when the next number would need one more bit than `x`.

The picture below does this for 40. Watch the orange bits, which differ between the two directions.

<figure data-figure="try-all"></figure>

It is correct, because every smaller number has failed by then. How long can it take? With 30 bits, which is the most this question allows, the next palindrome can be 49,152 away. A computer manages that.

But every two extra bits double the distance. For 64-bit numbers it passes 6 billion. In general the walk takes up to about √x steps, and each one reads all the bits. So the time is O(√x × log x), and the space is O(log x) for the bits.

## Copy the top half, then bump it if needed

Call the left half of the bits the top half, with the middle bit included when the length is odd. In a palindrome, the right side only repeats the top half in reverse. **So each top half makes exactly one palindrome, and a larger top half makes a larger one.**

Now we don't have to search. A top half smaller than the one in `x` always makes a number below `x`. So the first one worth trying is the top half of `x` itself.

The picture below builds that palindrome for 40. The grid above it lists every six-bit palindrome, with `x` in grey where it belongs. Watch which ones get crossed out.

<figure data-figure="mirror"></figure>

Counting up tested five numbers. Here we built one.

### When the copy isn't above x

The copied number can also land on `x` or below it. For 9 it lands on 9 itself. For 10, which is `1010`, it gives `1001`, and that is 9 again.

That top half has no other palindrome to offer. So add one to it, and copy again. The picture below shows this for 9.

<figure data-figure="bump"></figure>

One bump is always enough. The new number has a larger top half than `x`, so it is above `x`. No top half lies between the two, so no palindrome is skipped.

It is tempting to return `-1` as soon as the first copy is too small. The test `mirror-too-small` catches that: for 10 the answer is 5, because 15 is `1111`.

### When there is no larger top half

Adding one to the top half works as on paper, from its last bit leftwards. A 1 turns to 0 and carries. The first 0 turns to 1 and ends the walk.

If the top half is all ones, no 0 is there to stop the carry. The picture below shows it for 7.

<figure data-figure="no-room"></figure>

The top half would need another bit, and then the sum would be longer than `x`. So the answer is `-1`. This happens only when every bit of `x` is 1. If the top half is all ones but `x` has a 0 further right, the first copy is already above `x`.

### The cost

Copying visits each bit of the top half once, and so does the carry. A number `x` has about log x bits, so the time is O(log x). The bits are stored in a list, so the space is O(log x) too. For 64-bit numbers that is 32 copies, where counting up could take billions of steps.
