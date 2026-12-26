## Cut, multiply the parts, join

The two numbers arrive as text, and one letter in them has a rule of its own: `i * i` is -1. So there are two places to slip. One is reading the integers out of the text, and the other is that letter.

There is no slow way to beat here. Even the most direct solution reads four integers and makes four products, a fixed amount of work. So the insight below saves no time. It makes the answer right.

### Read the four integers

The plus sign stands between the two parts, so cut there. What comes before it is the real part. What comes after it, without the closing `i`, is the imaginary part. A part may have one to three digits and a minus sign, so never count characters.

The picture below cuts both texts of the first example. Watch `1+-2i`: the minus sign stays with the 2.

<figure data-figure="cut"></figure>

### Multiply piece by piece

Call the numbers `a + bi` and `c + di`. Each piece of the first must meet each piece of the second, as with any two sums in brackets. That gives four products: `ac`, `ad`, `bc` and `bd`.

The insight is to sort them by how many times `i` appears:

- `ac` has no `i`, so it goes to the real part.
- `ad` and `bc` have one `i`, so they go to the imaginary part.
- `bd` has `i` twice. Since `i * i` is -1, the letter disappears and the sign flips. So `bd` is taken away from the real part.

Step through the grid below, and watch where the orange box goes.

<figure data-figure="products"></figure>

Then join the real part, a plus sign, the imaginary part and `i`. The plus sign is always written. A negative imaginary part brings its own minus sign, which gives `11+-2i` as asked.

### Why it is correct

Two pieces times two pieces make exactly four products, and each is used once. A plain number and a number with `i` can never be added into one, so each product has only one place to go.

### Mistakes to avoid

**Adding `bd`.** This treats `i * i` as 1. On `2+3i` times `1+1i` it returns `5+5i`, and the answer is `-1+5i`.

<figure data-figure="sign-slip"></figure>

**Reading one character for the real part.** On `12+1i` the 2 is lost, and no error appears. The real part is simply read as 1, so on `12+1i` times `1+1i` the code returns `0+2i`, not `11+13i`.

<figure data-figure="one-digit"></figure>

**Tidying the sign.** Writing `11-2i` looks better, but the plus sign must stay. The first example catches this.

### Cost

There are four multiplications, one addition and one subtraction, whatever the values are. Each text has at most ten characters, so reading it is a fixed amount of work too. The time and the space are both O(1).
