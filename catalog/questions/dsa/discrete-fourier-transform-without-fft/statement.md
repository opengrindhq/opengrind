Given a list of real samples `x` of length `N`, compute its discrete Fourier transform, which is the value `X[k]` for every `k` from 0 to `N-1`. Do not use a built-in fast Fourier transform routine (the tests check only the output, so this rule is on your honor).

Each value is `X[k] = sum over n from 0 to N-1 of x[n] * e^(-2*pi*i*k*n/N)`, where `i` is the imaginary unit.

Return all the values as one flat list of 2N real numbers: the real part of `X[0]`, then its imaginary part, then the real and imaginary parts of `X[1]`, and so on up to `X[N-1]`. Answers are accepted within a small tolerance.

## Constraints

- `1 <= N <= 1000`, where `N` is the length of `x`
- `-1000 <= x[n] <= 1000`
- Each sample has at most three digits after the decimal point.
