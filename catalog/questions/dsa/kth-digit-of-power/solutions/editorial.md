## Divide out the digit

`k` counts from the right, but we read and write numbers from the left. And a number in a program has no boxes to look into: it is one value.

The simplest way turns the number into text. Work out `n ^ m`, write it as text, and take the character `k` places from the end. This is correct. It takes one step for each of at most 18 digits, and it stores all of them to read only one. Here that hardly matters. Still, we can read the digit from the number itself, with two divisions and no text.

### Drop what stands on the right

The units digit is easy to get. Divide by 10, and what is left over is that digit. So if the digit we want were the units digit, we would be done.

We can make it the units digit. Exactly `k - 1` digits stand to its right. Dividing by 10 and ignoring the fraction drops one digit from the right. Dividing by 100 drops two. In general, divide by a 1 with `k - 1` zeros. We call that number `unit`.

The picture below runs this on 2 to the power 10, which is 1024, with `k = 2`. Watch the digit at place 2 become the units digit.

<figure data-figure="drop-digits"></figure>

### Why it's correct

`unit` is what a 1 at place `k` is worth. Everything to the right of place `k` is worth less than one `unit`. So it can only make the fraction, and integer division ignores that. The digits from place `k` up stay as they were.

The next picture does the same for every `k`. The digits move one box to the right each time, and the green box is the answer.

<figure data-figure="every-place"></figure>

The ends need no special case. With `k = 1`, `unit` is 1 and nothing is dropped. When `n` is 0 the power is 0, which has one digit, and we return 0. When `m` is 0 the power is 1, and we return 1.

### The trap: counting from the left

Once the number is text, it is tempting to read character `k` from the front.

<figure data-figure="from-the-left"></figure>

The first example does not catch this. In 125 with `k = 2`, the digit is in the middle, so both counts reach the 2. The picture's test, `from-left-trap`, does catch it: the code returns 0, not 2. So does the second example.

There is a second trap in the size. The largest power, 15 to the power 15, has 18 digits. It is too large for a 32-bit integer, so use a 64-bit one. A floating point number holds only about 16 digits exactly, so the digits at its right end come out wrong. JavaScript needs `BigInt` for this reason.

### Cost

Working out the power takes `m` multiplications, and `unit` takes `k - 1`. The two divisions are single steps. That is O(m + k) time. We keep four numbers, so it is O(1) space.
