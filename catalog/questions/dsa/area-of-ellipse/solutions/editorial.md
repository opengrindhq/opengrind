## Add up thin strips

A rectangle's area is width times height. An ellipse has no single height: it is tallest in the middle and shrinks to nothing at the tips.

So cut it into upright strips. A thin strip is almost a rectangle, and the height hardly changes across it. At a point `x` from the centre, the ellipse is `2 × b × √(1 - (x / a)²)` tall. Use the height at each strip's middle, and add up width times height.

How many strips are enough? Start with 4, then cut each strip in 4 again. Stop when the sum moves by less than `10^-6`, the error we are allowed.

The picture below runs this on the first example. Watch the last column: each change is about an eighth of the one before.

<figure data-figure="cut-finer"></figure>

The last sum is within the allowed error, though it is still not exact.

The cost is O(n) time for n strips in the last cut, because the earlier cuts add up to less than that. Only a few numbers are kept, so it is O(1) space.

But n grows with the ellipse. The allowed error stays the same while the area gets bigger, so a large ellipse needs far more strips. This small one already took 262,144. With both lengths at 10,000, even 4 billion strips are not enough, and adding up that many is far too slow.

Look at what each strip multiplies, though. Every width has `a` in it, and every height has `b`. Nothing else in the sum depends on them. So the sum is `a × b` times one fixed number, the same for every ellipse. We only need to know that number.

## Stretch a circle

Set both lengths to 1. The ellipse is then a circle of radius 1, whose area is π. So the fixed number is π.

Here is the same fact as a picture. An ellipse is a circle of radius 1, pulled `a` times as wide and then `b` times as tall. Follow the small square through both pulls.

<figure data-figure="stretch"></figure>

So the area is `π × a × b`.

### Why it's correct

Cover the circle with tiny squares. The sideways pull makes each one `a` times as wide and no taller, so its area is multiplied by `a`. The upward pull then multiplies it by `b`. Every square changes by the same amount, so the whole area does too. The squares can be as small as we like, so the curved edge doesn't spoil this.

A length below 1 is a squeeze, and the same rule holds. It also doesn't matter which length is longer.

Two slips are common:

- **Squaring one length.** `π × a × a` is the area of a circle of radius `a`. On `a = 2`, `b = 3` it gives about 12.57, but the answer is about 18.85.
- **Using the full width and height.** `a` and `b` are measured from the centre. Doubling both gives four times the area.

Use the language's own value of π. Writing 3.14 is wrong by about 1 part in 2,000. Unless the ellipse is tiny, that is far more than the allowed error.

### Cost

Two multiplications, whatever the lengths are: O(1) time and O(1) space.
