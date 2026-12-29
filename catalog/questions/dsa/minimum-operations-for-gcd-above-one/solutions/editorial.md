## Clear the odd values left to right

The gcd depends on every value at once, and each operation changes two of them. It is hard to see which operation helps.

First, take the gcd of the whole list. If it is already above 1, the answer is 0.

Otherwise some common divisor has to appear. Could it be 3? If 3 divides both `a - b` and `a + b`, it divides their sum `2a` and their difference `2b`. Then it already divided `a` and `b`. The same holds for every odd prime, so no operation can create a shared odd factor. Only 2 is left: **every value must become even**.

So we can forget the sizes and look only at odd and even. The picture below shows what an operation does to each kind of pair. Two even values stay even, so they are left out.

<figure data-figure="odd-and-even"></figure>

Two odd neighbours cost one operation. An odd value beside an even one costs two.

That gives a direct method. Walk from left to right, and while a value is odd, apply the operation to it and its right neighbour. The last value has no right neighbour, so it uses the left one. The picture below does this on `[5, 7, 2, 3, 9, 1]`. Watch how many operations each odd value costs.

<figure data-figure="clear-values"></figure>

Finding the gcd takes O(n log C) time, where C is the largest value. The walk takes O(n), since no value needs more than two operations. The copy takes O(n) space. The changed values can reach four times the largest input, so they need 64 bits in C++ and Java.

## Count odd values and odd blocks

The walk never needed the new values. Its cost depends only on the blocks of odd values, where a block is a stretch of odd neighbours with no even value inside it.

- A block of even length `L` clears in pairs: `L / 2` operations.
- A block of odd length leaves one value over. Its pairs cost `(L - 1) / 2` and the last value costs 2, so `(L + 3) / 2` in all.

Add these up. Every odd value brings a half, and every block of odd length brings three halves more. The answer is `(odd values + 3 × blocks of odd length) / 2`.

The picture below counts both on the same list. Watch what happens to a block when it ends.

<figure data-figure="count-blocks"></figure>

The last block has no even value after it, so the code must close it after the loop. Without that, `[1, 2, 1]` gives 2 instead of 4.

### Why fewer is impossible

Call `(odd values + 3 × blocks of odd length) / 2` the score. It is zero only when every value is even. No operation lowers it by more than 1:

- **On two odd values**, two odd values go. The rest of their block splits in two, and there are never fewer blocks of odd length than before. The score drops by 1 at most.
- **On an odd and an even value**, one odd value is added. At most one block of odd length goes. That is `(1 - 3) / 2`, a drop of 1 at most.
- **On two even values**, nothing changes.

So the score is the least number of operations needed, and the walk uses exactly that many.

### The check that comes first

The formula assumes that the gcd is 1. The picture below runs the count on `[3, 9, 27]` without checking.

<figure data-figure="factor-missed"></figure>

### Cost

The gcd takes O(n log C) time and the count takes O(n). Only a few numbers are kept, so this is O(1) space.
