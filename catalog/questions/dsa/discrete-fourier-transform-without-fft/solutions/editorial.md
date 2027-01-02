## Turn each sample one step at a time

The sum in the question looks harder than it is, because of the factor `e^(-2πi·k·n/N)`. Once you see what that factor does to a sample, only additions are left.

A complex number is a point on a plane: its real part goes across, its imaginary part goes up. Multiplying a point by `e^(-i·a)` turns it clockwise about zero by the angle `a`. Its distance from zero stays the same.

So cut the circle into `N` equal parts. For output `k`, let one turn be `k` parts, clockwise. The factor tells sample `n` to make `n` of those turns.

The picture below follows a single sample. All the others are zero, so each output is just that sample after its turn.

<figure data-figure="one-sample"></figure>

With more samples, turn each one and add up the results. The real parts are added together, and so are the imaginary parts. The picture below does this for the first example, one output per step. Check each sum against the green places.

<figure data-figure="turn-and-add"></figure>

The code starts with sample `n` at `(x[n], 0)` and multiplies it by the same turn `n` times. That is correct, but slow. One output takes `0 + 1 + … + (N-1)` turns, about `N²/2`. All `N` outputs take O(n³) time: for 1,000 samples, about 500 million turns. Only the answer grows with the input, so it takes O(n) space.

## Turn each sample once, straight to its angle

Turns in the same direction add up. So `n` turns of `k` parts are one turn of `k × n` parts, and the sample can go there at once.

The angle is `-2π·k·n/N`. The turned sample is then `x[n]·cos(angle)` across and `x[n]·sin(angle)` up. Add the first to a real total and the second to an imaginary total. This is the formula computed exactly as written, often called the naive DFT.

In the picture below, each step fills one column with the directions the samples end up pointing in. Watch the two totals at the bottom: samples pointing right or left go into the real one, and samples pointing up or down into the imaginary one.

<figure data-figure="straight-there"></figure>

With four samples every direction lies on an axis. For other lengths a sample can point in between, and then it adds a share to both totals. Cosine and sine give those two shares.

### Why it's correct

Every output adds every sample exactly once, with exactly the factor the formula gives it. The real and imaginary parts never mix in an addition, so two separate totals are enough.

The trap is the minus sign. The samples must turn clockwise. The picture below leaves the minus out, on the samples `[0, 1, 0, 0]`. Red is where that code puts an output, and green is where it belongs.

<figure data-figure="wrong-way"></figure>

The first and third outputs still look right. So a test that checks only those outputs, or only the real parts, would miss the mistake.

### Cost

There are `N` outputs, and each looks at `N` samples with constant work for each. That is O(n²) time: a million steps for 1,000 samples. The answer holds `2N` numbers, so it takes O(n) space.

The fast Fourier transform gets to O(n log n) by sharing work between outputs. The limits here don't need it.
