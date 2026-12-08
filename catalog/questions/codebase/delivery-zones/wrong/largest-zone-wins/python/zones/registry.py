"""Every zone the service knows, and which one a point belongs to."""
from zones.checks import check_zone
from zones.zone import Zone

# The side of one square of the lookup grid, in metres. A zone is listed in every square its box
# reaches, so a point only has to be tested against the zones listed in its own square.
CELL = 1000
# A zone whose box reaches more squares than this is kept apart and tested on every lookup, so a
# zone as big as the map doesn't fill millions of squares.
WIDE = 4096


def cells(box):
    """The grid squares a box reaches, its edges included. Floor division, so a square of
    negative coordinates is as wide as any other."""
    for cx in range(box.min_x // CELL, box.max_x // CELL + 1):
        for cy in range(box.min_y // CELL, box.max_y // CELL + 1):
            yield cx, cy


class ZoneRegistry:
    def __init__(self):
        self.zones = {}  # zone id -> Zone, in the order they were added
        self.grid = {}  # (column, row) -> the zones whose box reaches that square
        self.wide = []  # zones too big to list square by square

    def add(self, zone_id, corners):
        check_zone(zone_id, corners, self.zones)
        zone = Zone(zone_id, corners)
        self.zones[zone_id] = zone
        box = zone.box
        squares = (box.max_x // CELL - box.min_x // CELL + 1) * (box.max_y // CELL - box.min_y // CELL + 1)
        if squares > WIDE:
            self.wide.append(zone)
        else:
            for cell in cells(box):
                self.grid.setdefault(cell, []).append(zone)
        return zone

    def get(self, zone_id):
        return self.zones.get(zone_id)

    def containing(self, x, y):
        """Every zone the point (x, y) is in."""
        listed = self.grid.get((x // CELL, y // CELL), [])
        return [zone for zone in self.wide + listed if zone.contains(x, y)]

    def find(self, x, y):
        """The zone the point (x, y) belongs to, or None when no zone covers it.

        Zones may overlap, as when a campus has its own zone inside a district's. The smaller
        zone is the more specific one, so it wins; of two the same size, the smaller id wins.
        """
        found = self.containing(x, y)
        if not found:
            return None
        return min(found, key=lambda zone: (-zone.size, zone.id))

    def near(self, zone_id):
        """The other zones whose box overlaps this zone's: the ones to look at by eye when a zone
        is drawn, in case two kitchens now share a street they shouldn't."""
        zone = self.zones[zone_id]
        return [other.id for other in self.zones.values() if other is not zone and other.box.overlaps(zone.box)]

    def __len__(self):
        return len(self.zones)

    def __iter__(self):
        return iter(self.zones.values())
