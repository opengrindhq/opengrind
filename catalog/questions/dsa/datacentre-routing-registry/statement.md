You keep a registry of datacentre regions. Each region has a name, a latitude and a longitude in degrees, a capacity, and a health state. A region is healthy when it is added.

Implement the class `RoutingRegistry` with three methods:

- `add_region(name, lat, lon, capacity)` adds a region and returns `true`. If the name is already registered, it changes nothing and returns `false`.
- `set_health(name, healthy)` sets the region's health and returns `true`. If the name is unknown, it changes nothing and returns `false`.
- `nearest(lat, lon)` returns the name of the region closest to the point `(lat, lon)`, among those that are healthy and have a capacity above zero. If there is none, it returns `"none"`.

The table below shows the fourth example: its regions, with their health at the time of the question, and the point it asks about.

<figure data-figure="question"></figure>

Distance is measured along the surface of a sphere with radius 6371 km. This is the great-circle distance, and the Haversine formula gives it from the two latitudes and longitudes.

If two regions are equally close, return the name that comes first in string order.

## Constraints

- The first call is always the constructor, with no arguments. Later calls follow it in order.
- At most 300 `add_region` calls.
- At most 1000 `set_health` and `nearest` calls in total.
- `-90 <= lat <= 90` and `-180 <= lon <= 180`. Either may have decimals.
- `0 <= capacity <= 10^6`. A call to `nearest` doesn't use up any capacity.
- Names are 1 to 20 characters long and use only letters and digits.
