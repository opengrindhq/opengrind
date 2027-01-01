## Measure the distance

Two circles can miss each other in two ways. They can be too far apart, or one can sit wholly inside the other. It is easy to check the first and forget the second.

Only one length changes the answer: the distance between the centers. Each way of missing puts a limit on it.

- **The far limit is `r1 + r2`.** Lay the two radii end to end. If they can't cover the distance, the circles are apart.
- **The near limit is `|r1 - r2|`.** To get from the big circle's center to its outline, the small circle must move out by that much. Any closer and it stays inside.

So the outlines meet exactly when the distance is from the near limit to the far limit, both included. On a limit, the circles touch.

The picture below puts the same two circles in five places. Watch where each dot lands on the line of distances, and which cases fall outside the blue stretch.

<figure data-figure="distances"></figure>

The distance itself is `√(dx² + dy²)`, where `dx` and `dy` are the differences between the two centers' coordinates. Most of the time it isn't a whole number, and a decimal root is rounded. On the test `one-past-touch` the centers are a hair more than 2 billion apart. The decimal root gives exactly 2 billion, so a near miss looks like a touch.

Whole numbers avoid that. A binary search finds `down`, the largest whole number whose square is at most `dx² + dy²`. It starts from 0 and `dx + dy` (signs dropped), since a straight line is never longer than going sideways and then up. If that square is exact, `up` is the same number. Otherwise `up` is one more. The limits are whole numbers too, so it is enough to check `|r1 - r2| <= down` and `up <= r1 + r2`.

### Cost

Each search halves the range from 0 to `D`, where `D` is `dx + dy`. That is at most 32 guesses here. For `T` cases that is O(T log D) time. The answers take O(T) space.

## Compare squared distances

The root is the hard part, and we never needed it. We don't have to know the distance, only which side of each limit it falls on.

None of these lengths is negative, so the larger length always has the larger square. We can square all three and compare those instead:

`(r1 - r2)² <= dx² + dy² <= (r1 + r2)²`

Every value is now a whole number, made with a few multiplications. Squaring also removes the sign of `r1 - r2`, so it doesn't matter which circle is larger.

The picture below runs the same five cases. The numbers are squares now, but each case is on the same side of each limit as before.

<figure data-figure="squares"></figure>

### Why it's correct

Below the near limit, the smaller circle lies wholly inside. Above the far limit, the circles are apart. Everywhere from one limit to the other, the outlines share a point. Squaring changes none of those three comparisons.

Checking only the far limit fails on `nested-trap`. Its centers are 1 apart and the radii are 7 and 2. The distance is well under 9, but the small circle never gets out to the big one's outline, so the answer is `NO`.

Use `<=` on both sides, since touching counts. With `<`, the touching circles of `example-1` would be called apart.

The squares also get big. Centers can be 2 billion apart in each direction, so `dx² + dy²` reaches 8 × 10¹⁸. That fits in a 64-bit integer but not in a 32-bit one. JavaScript's ordinary numbers lose digits at that size, so its solution uses `BigInt`.

### Cost

Each case takes a fixed number of steps, so `T` cases take O(T) time. The answers take O(T) space, and nothing else grows.
