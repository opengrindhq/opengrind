## Count up in binary

The recipe is given: add one, write the sum in binary, remove the leading 1. The work is in the middle step. Given a number, how do you find its binary digits?

Adding one in binary is easy, so the simplest way is to count. Start at 1 and add one `num` times.

To add one, look at the last digit. A 0 turns to 1, and we are done. A 1 turns to 0 and carries to the digit before it. If every digit was 1, a new 1 goes in front.

The picture below counts up for `num = 4`. Watch the last line: its first digit is left out, and the rest is the code.

<figure data-figure="count-up"></figure>

It is correct, but it writes every number on the way. Most steps change only a digit or two, so this is O(n) time, with O(log n) space for the digits. For the largest input that is a billion steps. We want the digits of one number without visiting the others.

## Binary of num plus one

First, look at what the leading 1 tells us. The picture below cuts the first seven numbers after their first digit.

<figure data-figure="first-digit"></figure>

The first digit is always 1, so the code is everything after it. Now we need those digits.

### Find the last digit first

In binary, each place is worth twice the one to its right: 1, 2, 4, 8. Every place but the last counts twos. So divide the number by 2, and what is left over can only be the last digit.

**The remainder by 2 is the last digit, and the quotient holds all the digits before it.** Nine is four twos and 1 left over, so `1001` ends in 1. The digits before it, `100`, are the number 4. So ask the same question about 4.

Stop when 1 is left. That is the leading digit, which the code leaves out.

The picture below finds the code of 8, so it writes 9. Watch the two orange cells: the full twos on one line become the number on the next.

<figure data-figure="halving"></figure>

### Why it is correct

Each pass finds the last digit and removes it, so no digit is missed. Halving a number above 1 never skips past 1, so the loop always stops there. For `num = 0` the number is 1 at once. The loop never runs, and the code is empty, as it should be.

Two slips are easy to make:

- **The order.** The first digit found is the last one in the code. Without turning them around, `num = 4` gives `10` instead of `01`.
- **The zeros.** Another idea is to subtract the value of the leading 1 and write what is left in binary. For `num = 8` that leaves 9 - 8 = 1, and gives `1` instead of `001`. A number drops its front zeros, but a code keeps them.

Most languages can write binary for you. In Python, `bin(num + 1)[3:]` cuts off the `0b` and the leading 1. Know the loop too, because an interviewer may ask for it.

### Cost

Each pass halves the number, and there is one pass for each digit of the code. That is O(log n) time, and O(log n) space for the digits. The largest input takes 29 passes.
