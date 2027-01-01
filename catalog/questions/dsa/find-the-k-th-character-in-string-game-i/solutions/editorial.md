## Build the word

The word is not given. It has to be grown, and every operation makes it twice as long.

The simplest way is to do what the rules say. Start with `a`, add the shifted copy, and stop when the word has at least `k` letters. Then read letter `k`.

The picture below grows the word for `k = 6`. Blue is the word before the operation. Orange is the copy it added.

<figure data-figure="build-word"></figure>

It is correct, because it is the rule itself. The word ends up shorter than `2k`, so this is O(k) time and O(k) space. For `k = 500` that is 512 letters, which is quick. But we make every letter and use only one. For a much larger `k`, the word would not fit in memory.

## Walk back through the copies

Look at one orange letter. It is the blue letter half a word earlier, moved one forward. So we don't need the whole word. We can follow our letter back to the one it was copied from, and again from there, until we reach the first `a`.

Number the places from 0, so letter `k` is at place `k - 1`. Then undo the operations, last one first. Each time, the word splits into two equal halves:

- **Our place is in the second half.** The letter was copied. Go back by half the length, and count one shift.
- **Our place is in the first half.** The letter was there before this operation. Nothing changes.

Watch the arrows in the picture below. Each one goes from a copy to its original, and moves the tinted letter below one on.

<figure data-figure="walk-back"></figure>

### Why it is correct

Each arrow undoes exactly one shift, and a letter in the first half has none to undo. Place 0 always holds the `a` we started with. So the answer is `a` moved forward by the number of arrows.

The usual slip is to count a shift for every operation. For `k = 3` that gives two shifts, which is `c`. The word is `abbc`, so the answer is `b`. Only the second operation added this letter: it is a copy of the first `a`, one shift on.

### Cost

The length halves each time, so there are about log₂ k steps. That is O(log k) time. Only a few numbers are kept, so it is O(1) space.

## Count the set bits of k - 1

The walk for `k = 6` started at place 5. It jumped back 4, did not move for the 2, then jumped back 1. So 5 was split into 4 + 1.

That is how binary writes a number: 5 is `101`, one 4, no 2, one 1. Each operation has its own digit. The digit is 1 when our letter was in the copy, and 0 when it was in the half that stayed. So the number of shifts is the number of 1s in `k - 1`. These 1s are called set bits.

The picture below reads the digits of 5 from the right. Each 1 moves the tinted letter one on.

<figure data-figure="read-digits"></figure>

### Why it is correct

Every whole number splits into powers of two in one way only, so the digits and the jumps always match. Reading from the right meets the operations in the order they ran. The order doesn't change the count.

The trap is counting the bits of `k` itself. For `k = 3`, binary `11` has two 1s, which gives `c`. But letter 3 is at place 2, binary `10`, with a single 1. The answer is `b`.

With `k` up to 500 there are at most 8 shifts, so the letter never passes `z`. The `% 26` is there so the code keeps the rule for any `k`.

### Cost

There is one step for each binary digit of `k - 1`. That is O(log k) time and O(1) space. Most languages also have a built-in bit count that does this loop in one call.
