## Turn the digits one at a time

Turning the page changes two things at once: what each digit reads as, and where it lands. It is easy to handle the first and forget the second.

The plain way copies what your hand would do. Write `n` as text, read it from the last character to the first, and write down what each one reads as. Then drop the zeros at the front and compare with `n`. It is correct, and it looks at each digit a few times. It keeps two extra strings, and the zeros need a rule of their own.

We can do the same walk with numbers alone. The last digit of `n` comes first after the turn, and it is also the easiest digit to reach. `rest % 10` gives it, and dividing by 10 removes it. So digits arrive in the order the turned number needs.

To write a digit on the right of `turned`, multiply `turned` by 10 and add the digit. The picture below does this for a longer number, `8906`. Watch the purple boxes: the 6 is taken first, reads as 9, and ends up in front.

<figure data-figure="build"></figure>

With at most nine digits, this saves little time. What it saves is the text and the rule for zeros. The picture below shows why, on `60`.

<figure data-figure="zero-in-front"></figure>

A version that returns `false` when the turned number starts with zero fails on `60`. The zero is dropped, and 9 is a different number from 60.

### Digits that can't be turned

Upside down, a `2`, `3`, `4`, `5` or `7` is not a digit. The code stops at the first one it meets, as the picture below shows on `1234`.

<figure data-figure="cant-turn"></figure>

### The number must change

Passing that check is not enough. `11` and `818` read the same after the turn, so they are not confusing. Neither is `69`, though both of its digits change. They swap places, and each reads as the other, so the page says 69 again.

This is where a near-miss breaks. It turns each digit but leaves it in its place, as the picture below shows on `69`.

<figure data-figure="in-place"></figure>

### Why it is correct

After each step, `turned` holds the digits taken so far, turned, in the order you would read them on the turned page. When none are left, it is the whole turned number. The code returns `true` only when every digit could be turned and the result differs from `n`. That is the definition of confusing.

For `0` the loop never runs. `turned` stays 0, which equals `n`, so the answer is `false`.

### Cost

The loop runs once for each digit, and the number of digits grows with the logarithm of `n`. That is O(log n) time, at most nine steps here. It keeps a few numbers and a fixed list of digits, so it is O(1) space. The turned number has at most nine digits too, so it fits in a 32-bit integer.
