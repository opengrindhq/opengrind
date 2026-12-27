Adding a region and setting its health are single map updates. The hard part is `nearest`. Latitude and longitude look like x and y on a page, but a gap in degrees is not a distance.

## Scan every region

Keep the regions in a hash map, a table that finds a region by its name. `add_region` checks for the name and then stores it. `set_health` finds the name and changes one flag.

For `nearest`, the tempting idea is to compare gaps in degrees, as if the map were flat. The picture below runs that on the fourth example. Watch Gdansk stay green to the end.

<figure data-figure="flat-paper"></figure>

It returns Gdansk, and the answer is Hamar. The next picture shows why. One degree of latitude is about 111 km everywhere. One degree of longitude gets shorter toward the poles, because the lines of longitude meet there.

<figure data-figure="degree-length"></figure>

### Measuring on a sphere

The Haversine formula makes that correction. Turn every angle into radians first, because `sin` and `cos` expect them. Then work out two parts:

- **North-south:** `sin²(latitude gap / 2)`.
- **East-west:** `sin²(longitude gap / 2)`, multiplied by the cosine of both latitudes. The cosine is 1 on the equator and 0 at a pole, so this is the shrinking.

<figure data-figure="two-parts"></figure>

Call the sum of the two parts `a`. The distance is `2 × 6371 × asin(√a)`. For two points on opposite sides of the sphere, rounding can push `a` just past 1, where `asin` has no answer. So cap `a` at 1.

The formula also handles the line where longitude jumps from 180 to -180. A gap of 350 degrees gives the same `sin²` as a gap of 10.

### One pass

Now go through the regions once and keep the closest so far. Before measuring a region, check that it is healthy and has capacity. The picture below runs the whole call. The shaded part is what a new bar must fit inside.

<figure data-figure="one-pass"></figure>

Hamar and Vyborg are equally far, so the name decides. In a map that keeps the order regions were added, code that only replaces the best on a shorter distance keeps the first one added. That fails `same-spot-three`, where three regions share one spot.

### Why it is correct

Every region is either skipped by the rules or compared with the best so far. So after the last region, no usable one is closer, and no equally close one has an earlier name. If nothing was ever measured, the answer is `"none"`.

### Cost

`nearest` looks at each of the `n` regions once, so it takes O(n) time. With 300 regions and 1000 calls, that is at most 300,000 distances. The other two methods take O(1) time on average. The C++ code uses a map sorted by name instead: those two take O(log n) there, and a tie falls to the earlier name by itself. The map holds one entry for each region, so it uses O(n) space.
