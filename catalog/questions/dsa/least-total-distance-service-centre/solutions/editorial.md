## Narrow down x, and y for each x

For any one spot, the total is easy to add up. But the centre can be anywhere, so there are endless spots to try. We need a way to rule out many at once.

Walk along a straight line past one customer. The distance falls until you are level with them, then rises. It never dips a second time. The sum over all the customers behaves the same way: it falls to its lowest value, then rises.

So compare two spots on the line. Nothing beyond the worse one can be better than it. Drop that end, and compare again. Shrinking a range like this is called ternary search.

A map has two directions, so search twice. An outer search narrows x. To judge one x, an inner search narrows y and finds the best spot on that upright line. The picture below runs five outer rounds on the fourth example. Watch the grey parts close in on the best x.

<figure data-figure="narrow"></figure>

### Why nothing is missed

The best totals of the upright lines also fall once and then rise. Take the best spots on two lines. Halfway between them, the total is at most the average of their two totals. So there is never a hump between two lines, and no second dip.

Drop only the outer third. The best spot may be in the middle one. Dropping both gives 14.27 on `example-4`, where the answer is 14.

### Cost

Each round keeps two thirds of the range. After 60 rounds, a range of 100 is narrower than one hundred-millionth. Each of the `r` outer rounds runs two inner searches of `r` rounds, and every total reads `n` customers. That is O(n × r²) time and O(1) space. For 50 customers it is about 700,000 distances, which fits the limit but is mostly wasted work.

## Move to a weighted average until the centre settles

That search only asks which of two spots is better. The customers can tell us more: which way to move.

Start at the average of the customers. Is that the best spot? The picture below puts three customers on one line and tries three places for the centre.

<figure data-figure="pulls"></figure>

Moving 1 closer to a customer saves 1, whether that customer is near or far. So every customer pulls equally hard. In a plain average, a customer twice as far away pulls twice as hard. That is why the average is the wrong spot.

To fix it, divide each customer's pull by its distance. This means a weighted average, where each customer has weight `1 / distance` from the current centre. Move the centre there. The distances have changed, so work out new weights and move again. Stop when the centre no longer moves.

The picture below runs four rounds on the fourth example. Watch the nearest customer's weight grow as the centre closes in.

<figure data-figure="settle"></figure>

The point with the smallest total distance is called the geometric median. This way of finding it is Weiszfeld's algorithm.

### Why it works

Say a customer is `d` away now and would be `D` away after a move. Then `(D² / d + d) / 2` is never less than `D`, and equals it when nothing moves. Add these up over all the customers. The weighted average is exactly the spot where that sum is smallest. So the real total there is no larger than it was.

If the centre stops between customers, the pulls cancel. The total has only one lowest value, so this is it.

### When the centre is on a customer

Then the distance is 0, and `1 / 0` has no value. The code skips that customer for the round. In `star`, the average is already on a customer. Without the skip, Python stops with an error.

The skip has a weak side. If the centre lands exactly on the best customer, the next round can send it away again. In `heavy-spot`, fifteen customers share one place and one is far away. The centre jumps between the two places for ever, and the last round ends on the far one: a total of 1,500, when the best is 100.

So when the rounds are over, work out the total at every customer's own spot too. Return the lowest.

### Cost

Each round reads the `n` customers once, so `r` rounds take O(n × r) time. Trying every customer's spot adds O(n²). Most inputs settle within a few hundred rounds, and the code never runs more than 5,000. A fixed handful of rounds is not enough: after 100, `example-3` is still 0.0001 too high. Only a few numbers are kept, so space is O(1).
