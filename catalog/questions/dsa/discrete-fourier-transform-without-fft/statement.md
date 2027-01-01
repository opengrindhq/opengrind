You are given `x`, a list of `N` real samples. Return its discrete Fourier transform: `N` complex numbers `X[0]` to `X[N-1]`. Each one is a sum over all the samples:

`X[k] = sum over n from 0 to N-1 of x[n] * e^(-2*pi*i*k*n/N)`

Here `i` is the imaginary unit, and `e^(i*a) = cos(a) + i*sin(a)` for any angle `a` in radians.

Return one flat list of `2N` real numbers: the real part of `X[0]`, its imaginary part, then the real and imaginary parts of `X[1]`, and so on up to `X[N-1]`.

<figure data-figure="question"></figure>

Each number may differ from the exact value by a millionth, or by a millionth of its size when it is larger than 1.

Do not call a built-in fast Fourier transform (FFT) routine. The tests can't see whether you did, so this rule is on your honour.

## Constraints

- `1 <= N <= 1000`, where `N` is the length of `x`
- `-1000 <= x[n] <= 1000`
- Each sample has at most three digits after the decimal point.
