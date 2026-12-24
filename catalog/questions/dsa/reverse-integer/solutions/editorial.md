## Peel digits and rebuild

Flipping digits is easy on paper. In code there are two things to work out: how to reach the digits, and what to do when the flipped number is too big.

You could write `x` as text, reverse the text and read it back as a number. That works, but the text takes extra space. You still have to handle the sign and the size. Plain arithmetic does the flip without any text.

Arithmetic gives us the last digit of a number: `rest % 10`. Dividing by 10 and dropping the remainder removes it. So we meet the digits from right to left, which is the order the answer needs.

To put a digit at the end of `flipped`, multiply `flipped` by 10 and add the digit. Multiplying moves every digit one place left, so the ones place is free. The picture below builds the answer this way for `4069`. Watch the first digit taken, 9, travel to the front.

<figure data-figure="build"></figure>

### Zeros and the sign

Work on `x` without its sign, and put the sign back at the end. Zeros at the end of `x` need no code of their own. The picture below shows why, on `-5070`.

<figure data-figure="zero-and-sign"></figure>

### When it does not fit

The largest signed 32-bit integer is 2,147,483,647, which has ten digits. A flipped number with nine digits or fewer always fits. Only the tenth digit can push it too far, as the picture below shows on `1000000003`.

<figure data-figure="too-big"></figure>

In C++ and Java, a 32-bit `flipped` would overflow at that last step, before any check at the end could see it. So the code builds the number in a 64-bit integer. Python integers grow as needed, and a JavaScript number holds far more than ten digits exactly. One check at the end is then enough.

That check needs both ends of the range. The picture below runs a version that looks only at the top end, on `-2000000009`.

<figure data-figure="both-ends"></figure>

Another near-miss keeps the low 32 bits of a result that is too big. On `1534236469` it returns 1056389759, a number that has nothing to do with the input. The answer is 0.

### With 32 bits only

An interviewer may not allow a wider integer. Then -2,147,483,648 has no positive form to work on. Its flip doesn't fit anyway, so return 0 for it before taking the sign off.

For the rest, check before each multiplication: if `flipped` is more than 214,748,364, the limit without its last digit, return 0.

If `flipped` is exactly 214,748,364, only a last digit above 7 could break the limit. That can't happen here. The digit added tenth is the first digit of a ten-digit `x`, so it is 1 or 2.

### Why it is correct

After each step, `flipped` holds the digits taken so far, in reverse order. When none are left, it holds all of them. The wider integer keeps every step exact, so the final check looks at the true result.

### Cost

The loop runs once for each digit, and `x` has at most ten. The number of digits grows with the logarithm of the size of `x`, so this is O(log |x|) time. It keeps a few numbers, so it is O(1) space.
