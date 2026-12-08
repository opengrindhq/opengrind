Write a class named ComplexNumber for a complex number whose real part and imaginary part are both integers.

The constructor takes the real part and then the imaginary part.

plus(real, imag) adds the complex number real + i*imag to this number. This number changes, and the method returns nothing.

multiply(real, imag) multiplies this number by real + i*imag. This number changes, and the method returns nothing.

print() returns this number as text in the form a + ib: the real part, a space, a plus sign, a space, the letter i, then the imaginary part with no space in between. A negative imaginary part keeps its minus sign, so the parts 7 and -2 give 7 + i-2.

A test runs its calls in order. The constructor is always first. The answer lists what each call returns, with null for the constructor, plus and multiply.

## Constraints

- `1 <= number of calls in a test <= 100,000`, counting the constructor
- `-10^4 <= every real or imaginary part passed in <= 10^4`
- Every part of the number stays within the 32-bit signed integer range.
