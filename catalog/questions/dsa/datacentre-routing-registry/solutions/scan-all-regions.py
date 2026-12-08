import math


def haversine_km(lat1, lon1, lat2, lon2):
    p1, p2 = math.radians(lat1), math.radians(lat2)
    dp = p2 - p1
    dl = math.radians(lon2 - lon1)
    a = math.sin(dp / 2) ** 2 + math.cos(p1) * math.cos(p2) * math.sin(dl / 2) ** 2
    return 2 * 6371.0 * math.asin(math.sqrt(min(1.0, a)))


class RoutingRegistry:
    def __init__(self):
        self.regions = {}

    def add_region(self, name, lat, lon, capacity):
        if name in self.regions:
            return False
        self.regions[name] = [lat, lon, capacity, True]
        return True

    def set_health(self, name, healthy):
        if name not in self.regions:
            return False
        self.regions[name][3] = healthy
        return True

    def nearest(self, lat, lon):
        best = None
        for name, (rlat, rlon, capacity, healthy) in self.regions.items():
            if not healthy or capacity <= 0:
                continue
            # Comparing (distance, name) pairs breaks exact ties by name.
            key = (haversine_km(lat, lon, rlat, rlon), name)
            if best is None or key < best:
                best = key
        return "none" if best is None else best[1]
