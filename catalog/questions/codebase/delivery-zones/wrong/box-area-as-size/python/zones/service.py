"""DeliveryZones: which zone delivers to an address, and how many orders each zone has had.

    zones = DeliveryZones()
    zones.add_zone("old-town", [[0, 0], [800, 0], [800, 600], [0, 600]])
    zones.zone_at(400, 300)              # 'old-town'
    zones.place_order("o1", 400, 300)    # 'old-town'
    zones.orders_in("old-town")          # 1
"""
from zones.mapfile import read_zones
from zones.orders import OrderBook
from zones.registry import ZoneRegistry


class DeliveryZones:
    def __init__(self):
        self.registry = ZoneRegistry()
        self.orders = OrderBook()

    def add_zone(self, zone, corners):
        """Takes a new zone: its id, and its corners in order around it as [x, y] pairs."""
        self.registry.add(zone, corners)

    def zone_at(self, x, y):
        """The id of the zone that delivers to (x, y), or "" when none does."""
        found = self.registry.find(x, y)
        return found.id if found else ""

    def place_order(self, order, x, y):
        """Records an order for the address (x, y) and returns the zone it went to, or ""."""
        zone = self.zone_at(x, y)
        self.orders.record(order, zone)
        return zone

    def orders_in(self, zone):
        """How many orders the zone has had."""
        return self.orders.count(zone)

    def load_map(self, text):
        """Adds every zone in a file from the map tool, and returns how many there were."""
        zones = read_zones(text)
        for zone_id, corners in zones:
            self.registry.add(zone_id, corners)
        return len(zones)

    def neighbours(self, zone):
        """The zones whose box overlaps this zone's, by id."""
        return sorted(self.registry.near(zone))

    def describe(self, zone):
        """One line about a zone, for the operations team's terminal."""
        found = self.registry.get(zone)
        if found is None:
            return f"{zone}: no such zone"
        box = found.box
        return (
            f"{found.id}: {len(found.corners)} corners, {abs(found.area_km2):.2f} km2, "
            f"{box.width} x {box.height} m, {self.orders.count(zone)} orders"
        )

    def stats(self):
        return {
            "zones": len(self.registry),
            "orders": len(self.orders),
            "turned_away": self.orders.turned_away,
            "busiest": self.orders.busiest(3),
        }
