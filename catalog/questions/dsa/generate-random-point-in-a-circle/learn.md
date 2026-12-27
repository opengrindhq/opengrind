## Pattern

Turning even random numbers into an even spread over a shape: draw from a simpler shape and reject what falls outside, or draw a share of the area and work back to a distance.

## Key insight

The area must be even, not the distance. The circle out to distance `d` holds `(d / radius)²` of the area, so draw that share evenly and take `d = radius * sqrt(share)`.

## Questions that lead there

1. Show `question`. If I call it a thousand times, how many points should land in the right half? And in a region with a tenth of the area?
2. Which shape could you draw from evenly with just a random x and a random y?
3. The circle sits inside that square. What would you do with a point in a corner? Show `every-draw`, then step through it.
4. Why are the points we keep still evenly spread?
5. About how many draws does one point need? Is there a most?
6. We'd like to be inside on the first draw. What if we pick a direction and a distance?
7. Pick both evenly. How much of the area lies within half the radius? How many of the points? Show `bunched` one stage at a time.
8. What has to be even, then, if it isn't the distance? Show the four rings of `equal-rings`.
9. The circle out to distance d holds what share of the area? Turn that round: which distance goes with a given share? Now show the rulers, then the points.
10. Predict the ring from the share before each step of `three-points`.

## Traps

- **An even distance.** Ask how many of 600 points should land within half the radius. Let them run `medium-disc`: they get about 300, not 150.
- **Forgetting the centre.** The point is right for a circle at the origin only. Let them run `example-2`.
- **Comparing with the radius, not its square.** Ask what x × x + y × y measures. Let them run `medium-disc`: the points fill a circle of the wrong size.
- **Pushing a corner point back to the rim.** It saves a draw, but the rim gets every corner's points. Let them run `large-disc`.
- **Picking x first, then y from what fits.** Each x gets the same number of points, though the circle is much less tall near its left and right ends. Let them run `large-disc`.
- **One random number for both the share and the angle.** Every point then lies on one spiral. The tests count points in a few regions and don't catch this, so ask what the picture would look like.

## Prerequisites

- A random number that is even between 0 and 1.
- The area of a circle, and distance from x and y.
- Cosine and sine, to turn an angle and a distance into x and y.
