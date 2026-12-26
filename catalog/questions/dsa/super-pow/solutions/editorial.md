## Multiply one at a time

The answer is a remainder below 1337, but the number we divide is too big to write down. Even the exponent doesn't fit in an integer.

Start with a small exponent. `a` to the power 6 is six copies of `a` multiplied together, so multiply by one copy at a time.

The product would soon grow too long, so shrink it as we go. Split it into whole 1337s and what is left. However often we multiply again, the whole 1337s stay whole 1337s. They never change the final remainder, so we can drop them after every step.

The picture below works out 10 to the power 6. Watch the orange products: each one has whole 1337s to take out.

<figure data-figure="one-copy"></figure>

The numbers now stay small, but the count of steps doesn't. There is one multiplication for each unit of the exponent, so the time is O(E) for an exponent of value E. With 2,000 digits, that loop never ends. Holding the exponent takes O(L) space for its L digits.

## Build the exponent one digit at a time

We can't count up to the exponent, but we can read its digits. So ask what one more digit does.

Take 5 to the power 26. After the digit 2, we have two copies of 5. After the digit 6, we need 26 copies. That is ten times the two we had, and six more.

<figure data-figure="copies-in-tens"></figure>

We already know what the blue column multiplies to: it is the result so far. So we never multiply its copies again. Ten old results and `d` new copies of `a` give the new result. If `e` is the exponent read so far, the rule is:

`a^(10e + d) = (a^e)^10 × a^d`

Start with the result 1, which is `a` to the power 0. Read the digits from left to right and apply the rule to each one, keeping only remainders.

The picture below runs this on `a = 5` and `b = [2, 6, 0]`. The last digit adds no orange boxes, but the ten blue ones are still needed.

<figure data-figure="read-digits"></figure>

### Why it is correct

After each digit, the result is `a` raised to the exponent read so far, as a remainder. It is true at the start, and the rule keeps it true. After the last digit, the exponent read is all of `b`.

A digit 0 is easy to skip by mistake, because it adds no copies. On `trap-last-digit-zero` that leaves the answer for 26 instead of 260.

### Why not shrink the exponent?

You may know a shortcut called Euler's theorem. If `a` shares no factor with 1337, the remainders of its powers repeat every 1140 steps. So whole 1140s can be taken out of the exponent.

But 1337 is 7 × 191, and the theorem says nothing about multiples of 7 or 191. The picture below tries the shortcut on 7 to the power 1140, the test `trap-totient-seven`.

<figure data-figure="shrunk-to-nothing"></figure>

Reading the digits needs no such condition on `a`.

### Cost

Each digit needs two small powers, and no exponent there is above 10. The code gets them by repeated squaring, where each squaring doubles the exponent. Even plain loops would do, with at most 19 multiplications between them.

So the work per digit is constant, and the time is O(L) for L digits. Only a few numbers are stored, so the space is O(1).

In C++ and Java, multiply in 64-bit integers and reduce `a` before you square it. The largest `a` squared doesn't fit in 32 bits.
