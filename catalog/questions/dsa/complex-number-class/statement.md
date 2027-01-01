A complex number has a real part and an imaginary part. It is written `a + ib`, where `i * i = -1`.

Build a class `ComplexNumber` for a complex number whose two parts are integers:

- `ComplexNumber(real, imag)` sets the two parts.
- `plus(real, imag)` adds the complex number `real + i*imag` to this number. It changes this number and returns nothing.
- `multiply(real, imag)` multiplies this number by `real + i*imag`. It changes this number and returns nothing.
- `print()` returns this number as text, in the form `a + ib`.

In the text, the plus sign is always there, with one space on each side. The imaginary part follows the `i` with no space, and a negative one keeps its minus sign. So the parts 7 and -2 give `7 + i-2`. A part that is zero is still printed.

The picture shows the calls of the last example, and the text it ends with.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of calls in a test <= 100,000`, counting the constructor
- `-10^4 <= every real or imaginary part passed in <= 10^4`
- Both parts of the number always fit in a 32-bit signed integer.
