## Split, multiply the parts, join

Each string has the form `real+imaginaryi`. Cut the string at its plus sign, drop the trailing `i`, and read the two integers. Call the first complex number `a + bi` and the second `c + di`.

Multiply them with ordinary algebra:

- `(a + bi)(c + di) = ac + adi + bci + bdi²`
- The letter `i` squared is -1, so the last term becomes `-bd`.
- The real part is `ac - bd`, and the imaginary part is `ad + bc`.

Write the answer as the real part, a plus sign, the imaginary part, and the letter `i`. A negative imaginary part comes out with a plus sign and then a minus sign, which is exactly the form the statement asks for.

Walk through `num1 = "3+4i"` and `num2 = "1+-2i"`. The parts are `a = 3`, `b = 4`, `c = 1`, `d = -2`:

- Real part: `3 × 1 - 4 × (-2) = 3 + 8 = 11`
- Imaginary part: `3 × (-2) + 4 × 1 = -6 + 4 = -2`

The answer is `11+-2i`.

The work is four multiplications and two additions, whatever the values are, so the time is constant. The space is constant too.
