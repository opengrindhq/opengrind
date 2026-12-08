"""One delivery zone: a part of the city drawn as a polygon, with an id.

The corners go around the zone in order, and each corner is joined to the next by a straight
side. The sides never cross each other. A point on a side, or on a corner, is in the zone: a
kitchen delivers to both sides of the street that bounds it.
"""
from zones.geometry import Box, on_segment, twice_area


class Zone:
    def __init__(self, zone_id, corners):
        self.id = zone_id
        self.corners = [(x, y) for x, y in corners]
        self.sides = list(zip(self.corners, self.corners[1:] + self.corners[:1]))
        self.box = Box.around(self.corners)
        self.size = abs(twice_area(self.corners))  # twice the area, in square metres

    @property
    def area_km2(self):
        return self.size / 2 / 1_000_000

    def contains(self, x, y):
        """Whether the point (x, y) is in the zone, its border included."""
        if not self.box.contains(x, y):
            return False
        if self.on_border(x, y):
            return True
        return self.crossings(x, y) % 2 == 1

    def on_border(self, x, y):
        return any(on_segment((x, y), a, b) for a, b in self.sides)

    def crossings(self, x, y):
        """How many sides a ray from (x, y) toward larger x passes through. A point that is
        not on the border is inside when that number is odd."""
        count = 0
        for (ax, ay), (bx, by) in self.sides:
            if ay == by:
                continue
            if min(ay, by) <= y <= max(ay, by) and y != by:
                at = ax + (y - ay) * (bx - ax) / (by - ay)
                if at > x:
                    count += 1
        return count

    def __repr__(self):
        return f"Zone({self.id!r}, {len(self.corners)} corners)"
