You keep a registry of datacentre regions. Each region has a name, a latitude and a longitude in degrees, a capacity, and a health state. A region is healthy when it is added.

Implement the class `RoutingRegistry` with three methods.

`add_region(name, lat, lon, capacity)` adds a region and returns `true`. If the name is already registered, it changes nothing and returns `false`.

`set_health(name, healthy)` sets the region's health and returns `true`. If the name is unknown, it changes nothing and returns `false`.

`nearest(lat, lon)` returns the name of the closest region that is healthy and has a capacity above zero, measured from the point `(lat, lon)`. Distance is the great-circle distance on a sphere of radius 6371 km, worked out with the Haversine formula from the two latitudes and longitudes. If two regions are equally close, return the name that comes first in string order. If no region qualifies, return `"none"`.

## Constraints

- The first call is always the constructor with no arguments. Later calls follow it in order.
- At most 300 `add_region` calls.
- At most 1000 `set_health` and `nearest` calls in total.
- `-90 <= lat <= 90` and `-180 <= lon <= 180`. Either may have decimals.
- `0 <= capacity <= 10^6`.
- Names are non-empty, at most 20 characters long, and use only letters and digits.
