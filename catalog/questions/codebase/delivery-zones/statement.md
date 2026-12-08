This service decides which kitchen delivers to an address. The operations team draws the city's delivery zones as polygons on the map, and every order goes to the zone its address is in. The service also counts the orders each zone has had.

A position is a pair of integers: metres east (x) and north (y) of the city centre, so west and south of it are negative. No position is more than 1,000,000 metres from the centre either way. Because every coordinate is whole, every answer is exact.

A zone has an id made of lowercase letters, digits and hyphens, such as `old-town`, and at least three corners. The corners are listed in order around the zone, either way round and starting at any corner, and the first is not repeated at the end. The sides of a zone never cross each other. Each zone is added once, and each order is placed once.

Three rules decide where an order goes:

- A point on a zone's border, on a side or exactly on a corner, is in that zone.
- Zones may overlap. A point in several zones belongs to the one with the smallest area. Of zones with the same area, it belongs to the one whose id comes first, compared as text, so `z10` comes before `z9`.
- An order goes to the zone its address is in when it is placed, and stays there. A zone added later doesn't take orders already placed.

Customers have reported two wrong answers, and the city team wants to load every zone in the city and a whole day of orders, which today runs out of time.

You've joined the team that owns it. The tests call `DeliveryZones` in `{{path:service}}`:

- `{{sig:add_zone}}` takes a zone's id and its corners, as a list of `[x, y]` pairs.
- `{{sig:zone_at}}` returns the id of the zone the point is in, or the empty string when no zone covers it.
- `{{sig:place_order}}` records an order for the address (x, y) and returns the zone it went to, or the empty string. An order no zone covers is counted nowhere.
- `{{sig:orders_in}}` returns how many orders went to the zone: 0 for a zone with none, or for an id never added.
