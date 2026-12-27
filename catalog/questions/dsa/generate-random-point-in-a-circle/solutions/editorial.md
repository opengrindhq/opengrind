A computer gives us even random numbers along a line. A circle isn't a line. Turn two of those numbers into a point carelessly, and some parts of the circle get more than their share.

## Draw in the square around the circle and keep the inside points

A square is easy. A random x and a random y, both even from `-radius` to `radius`, give every part of the square the same chance.

So draw from the square that just holds the circle. If the point is inside the circle, return it. If it's in a corner, throw it away and draw again. The picture below makes all nine calls of the fourth example. Watch what happens to the draws that land in a corner.

<figure data-figure="every-draw"></figure>

This is called **rejection sampling**. It's fair because no inside point is treated differently from another. Throwing corners away changes nothing about how the inside points are spread.

To test a point, compare `x * x + y * y` with `radius * radius`. Comparing it with `radius` alone cuts out a circle of the wrong size.

### Cost

The circle covers about 79% of the square, so a call needs about 1.27 draws on average. That is O(1) expected time and O(1) space. But no single call has a limit: a very unlucky one could draw many times.

## Random distance with a square root, and a random angle

Can we land inside the circle on the first draw, every time? Pick a direction and a distance from the centre, and the point can't fall outside. The direction is an even angle over the full turn. The distance is the hard part.

The tempting choice is an even distance from 0 to the radius. The picture below shows where that puts 24 points.

<figure data-figure="bunched"></figure>

Half the points sit in a quarter of the area. On the 600 points of the test `medium-disc`, this version puts about 300 within half the radius. It should be about 150.

What must be even is the area, not the distance. The circle out to distance `d` holds `(d / radius)²` of the whole area. So draw that share evenly, then ask which distance has it. The answer is `radius * sqrt(share)`. The next picture shows how the square root stretches the shares near the centre and squeezes those near the rim.

<figure data-figure="equal-rings"></figure>

Now each quarter of the shares lands in its own quarter of the area. The same holds for any thinner ring, so every ring gets its fair number of points. The even angle then spreads them fairly around the ring.

The picture below runs three calls. Each one needs only a share and an angle. Match each share in the table with the colour its point lands in.

<figure data-figure="three-points"></figure>

Cosine and sine turn the distance and the angle into steps across and up. Both start at the centre, so the last thing to do is add the centre's coordinates. A version that forgets this fails on the second example, where the circle is far from the origin for its size.

Use two separate random numbers. If one number gives both the share and the angle, all the points lie on a single spiral.

### Cost

Each call draws two numbers and does a fixed amount of arithmetic, so it is O(1) time in every case. Only the radius and the centre are stored: O(1) space.
