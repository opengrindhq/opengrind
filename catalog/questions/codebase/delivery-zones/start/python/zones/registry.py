"""Every zone the service knows, and which one a point belongs to."""
from zones.checks import check_zone
from zones.zone import Zone


class ZoneRegistry:
    def __init__(self):
        self.zones = {}  # zone id -> Zone, in the order they were added

    def add(self, zone_id, corners):
        check_zone(zone_id, corners, self.zones)
        zone = Zone(zone_id, corners)
        self.zones[zone_id] = zone
        return zone

    def get(self, zone_id):
        return self.zones.get(zone_id)

    def containing(self, x, y):
        """Every zone the point (x, y) is in."""
        return [zone for zone in self.zones.values() if zone.contains(x, y)]

    def find(self, x, y):
        """The zone the point (x, y) belongs to, or None when no zone covers it.

        Zones may overlap, as when a campus has its own zone inside a district's. The smaller
        zone is the more specific one, so it wins; of two the same size, the smaller id wins.
        """
        found = self.containing(x, y)
        if not found:
            return None
        return min(found, key=lambda zone: (zone.size, zone.id))

    def near(self, zone_id):
        """The other zones whose box overlaps this zone's: the ones to look at by eye when a zone
        is drawn, in case two kitchens now share a street they shouldn't."""
        zone = self.zones[zone_id]
        return [other.id for other in self.zones.values() if other is not zone and other.box.overlaps(zone.box)]

    def __len__(self):
        return len(self.zones)

    def __iter__(self):
        return iter(self.zones.values())
