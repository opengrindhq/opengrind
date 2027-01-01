## Take one candy at a time

The arithmetic here is small. What needs care is the request the jar can't meet.

Start by doing exactly what the task says. Keep two counts: how many candies are `left`, and how many you have `taken`. Take one candy, change both counts, and stop when `taken` reaches `k`.

The picture below does this for a jar of 12 and a request for 7. The bottom row has one box for each candy asked for. Watch the boxes fill while the number left goes down.

<figure data-figure="one-by-one"></figure>

Now ask a jar of 3 for 8 candies. The jar empties while boxes are still waiting. So before each candy, check that one is left. If none is, the order is invalid and the answer is -1.

<figure data-figure="runs-out"></figure>

Where that check sits matters. It runs only when another candy is still needed. Taking the very last candy is fine if nobody wants one more.

This is correct, but it takes one step per candy. The loop stops when the request is met or the jar is empty, so it runs min(n, k) times. That is O(min(n, k)) time and O(1) space. With at most 10,000 candies it is fast enough. Still, every step does the same thing, so we can do them all together.

## Check the request, then subtract

The jar runs out early only when `k` is greater than `n`. We know both numbers at the start, so one comparison settles it before we take anything.

If the request fits, each candy taken lowers the count by one. Taking `k` of them lowers it by `k`, so the answer is `n - k`. The picture below makes the check, then takes all seven candies at once.

<figure data-figure="together"></figure>

### The two edges

A request for the whole jar is valid. It leaves 0 candies, and 0 is a real answer. A request for more than the jar is invalid. The next picture puts one of each against the same jar of 3.

<figure data-figure="edge"></figure>

So the check must be `k > n`, not `k >= n`. With `>=`, a jar of 5,000 and a request for 5,000 returns -1, but the answer is 0.

Leaving the check out is wrong too, and it can hide. When the request is one more than the jar, `n - k` happens to be -1, the right answer. With a jar of 3 and a request for 8 it gives -5.

### Why it's correct

Either `k` is greater than `n` or it isn't. In the first case the task asks for -1. In the second the jar has enough candies, and exactly `k` of them leave.

### Cost

One comparison and at most one subtraction, whatever the numbers are. That is O(1) time. Nothing is stored, so it is O(1) space.
