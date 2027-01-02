## Take digits off the end

None of the three steps is hard alone. What goes wrong is the order of the digits, and the zeros.

A number gives up its last digit easily. The remainder on dividing by 10 is the last digit, and dividing by 10 removes it. So start there.

To reverse `n`, take its last digit, then the next one, and write each at the end of a new number. Multiplying by 10 makes room, and adding puts the digit in. The picture below does this for 345.

<figure data-figure="reversing"></figure>

Zeros at the end of `n` need no special care. In the picture below, watch the reversed number stay at 0 until the 1 arrives.

<figure data-figure="zeros-first"></figure>

Now square the reversed number and take the square apart the same way. This time the order works against us. The digits come out last first, but the answer needs them first to last. So each even digit goes in front of the ones already kept.

<figure data-figure="from-the-end"></figure>

Adding them at the end instead returns `4 8 4 2` for 345. The answer is `2 4 8 4`.

There is one more trap. The loop runs while the number is above 0, so for `n = 0` it never starts. The square is 0, and 0 is an even digit, so the answer is `0`. The code returns it separately.

Let `d` be the number of digits in `n`. The square has at most `2d` digits. Putting a digit in front copies the whole text again, so the time is O(d²). The text takes O(d) space. With seven digits at most, this is fast enough. But it has two orders to keep straight and a special case for 0.

## Reverse, square, then filter

Text already holds its digits from left to right, **the order the answer needs**. So use numbers only to multiply, and text to read digits.

Write `n` as text and reverse it. Then turn that text into a number before squaring. This is also where the leading zeros drop away, as the picture below shows for 1200.

<figure data-figure="text-to-number"></figure>

Next, write the square as text and read it from the left. Keep each even digit, and join the kept ones with single spaces. The picture below does this for 345. Watch the kept digits stay in order.

<figure data-figure="left-to-right"></figure>

### Why it's correct

Each digit of the square is read once, from left to right. It is kept exactly when it is even. Kept digits join the end, so they stay in the square's order.

Joining puts a space only between two digits. One digit gets no space, and no digits give an empty string. For `n = 0`, the square is the text `0`, so the loop keeps it with no special case.

### Zero is even

It is easy to write the list of even digits as 2, 4, 6 and 8. The picture below runs that version on 99.

<figure data-figure="zero-left-out"></figure>

### A large square

The largest reversed number is 999999, and its square is 999998000001. That doesn't fit in 32 bits, so C++ and Java need a 64-bit type for the square.

### Cost

Each step goes over the digits of `n` or of its square once, so the time is O(d). The texts take O(d) space.
