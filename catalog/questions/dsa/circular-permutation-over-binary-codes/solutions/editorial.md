## Move a loop to start

Listing every number once is easy. The hard part is the order. Each step may change only one bit, the last number must lead back to the first, and the list must begin at `start`.

Counting up fails at once. Going from 1 to 2 turns `01` into `10`, which changes two bits. Trying one flip after another and backing out of dead ends could take very long, because the list has up to 65,536 numbers.

So split the task in two. First, how do we make a list begin at `start`? Second, how do we find any list that loops at all?

### Beginning at start is free

Suppose we already have a loop that begins at 0. XOR every number in it with `start`. XOR with a fixed number flips the same bits every time: the ones where `start` has a 1.

The picture below does this for `n = 3` and `start = 6`, which is `110`. The left list is a loop from 0, and the right list is the answer. Watch the purple digit: it is always in the same column on both sides.

<figure data-figure="move-start"></figure>

Two neighbours get the same flips. Where they matched, they still match. Where they differed, they still differ. So every one-bit step stays a one-bit step, and so does the step from last to first.

The first number was 0, and 0 XOR `start` is `start`. No number repeats either, because doing the same flips again gives back the number we had.

### A loop that begins at 0

Now we need the left list. Count `i` up from 0, and write a new number for each `i`. Put a 1 wherever a digit of `i` differs from the digit to its left. The first digit is compared with a 0.

Shifting `i` right by one puts each digit under its right-hand neighbour. So XOR does all the comparisons at once: `i ^ (i >> 1)`.

The picture below builds the loop from 0, with `start` left out. Blue marks the digits that counting just flipped. However many there are, only one digit of the code changes.

<figure data-figure="build-loop"></figure>

Counting up by one always flips a run of digits at the right end. Inside the run, both digits of a pair flip, so they compare the same as before. Only the leftmost digit of the run has a left neighbour that stayed put. So exactly one comparison changes.

The last `i` is all ones. Only its first digit differs from its left, so the last code is the top bit alone, one bit from 0. The loop closes.

No code appears twice. Reading from the left, each digit of `i` can be worked out from the code, so two positions can't share one. This order is called the reflected Gray code.

### Both in one pass

The number at position `i` is `start ^ i ^ (i >> 1)`. One loop over `i` writes the whole answer.

The trap is adding `start` instead of using XOR. Adding carries from one bit into the next, so a one-bit step can turn into several. With `start = 5`, the first step 0 to 1 becomes 5 to 6, which is `101` to `110`. The test `four-bits-five` catches it.

### Cost

Each of the `2^n` numbers takes one shift and two XORs, so this is O(2^n) time. The answer takes O(2^n) space, and the work beside it is O(1). No answer can be faster, since `2^n` numbers must be returned.
