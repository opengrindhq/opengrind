## Count the bars before each asterisk

An asterisk can have a bar on each side and still be outside. Those two bars may belong to different pairs. So the nearest bars alone don't tell us enough.

The number of bars before the asterisk does. Bars pair up from left to right, two at a time:

- **An even number of bars:** each one has its partner. Every pair that opened has closed, so the asterisk is outside. Zero bars is even too.
- **An odd number of bars:** the latest one has no partner yet. Its pair is still open, so the asterisk is inside it.

The simplest code does just that. At each asterisk, it goes back to the start of the string and counts the bars before it. The picture below runs this on the fourth example. Watch the third asterisk: it has two bars before it, so it counts.

<figure data-figure="bars-before"></figure>

This is correct, but it counts the same bars again for every asterisk. With `n` characters there can be about `n` asterisks, each looking back over up to `n` boxes. That is O(n²) time and O(1) space.

## Flip a flag at each bar

We never needed the number of bars, only whether it was odd or even. Each bar changes odd to even, or even to odd. So one true-or-false value, a flag, can remember it as we go.

Call the flag `inside`. It starts as false, because no pair is open before the first bar. Then walk the string once:

- At a bar, flip `inside`. The bar opens a pair if none is open, and closes the open one otherwise.
- At an asterisk, add 1 to `count` if `inside` is false.
- At a letter, do nothing.

The picture below runs this on the same string. Watch the blue boxes: they start at the first bar of a pair and stop at its second.

<figure data-figure="flip"></figure>

### Why it is correct

At every character, `inside` is true exactly when an odd number of bars came before it. That is the test the first approach used, so both count the same asterisks.

A common slip is to handle only the first pair of bars. It finds two bars, leaves out the asterisks between them, and counts all the others. On `*|*|*|*|` that gives 3. The last asterisk is inside the second pair, so the answer is 2. The flag has no such trouble, because it treats every bar the same way.

### Cost

Each character is read once, with constant work, so this takes O(n) time. It keeps one flag and one number, so it uses O(1) space.
