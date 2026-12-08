import math


def haversine_km(lat1, lon1, lat2, lon2):
    p1, p2 = math.radians(lat1), math.radians(lat2)
    dp = p2 - p1
    dl = math.radians(lon2 - lon1)
    a = math.sin(dp / 2) ** 2 + math.cos(p1) * math.cos(p2) * math.sin(dl / 2) ** 2
    return 2 * 6371.0 * math.asin(math.sqrt(a))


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
        # Wrong on purpose: on a tie, keeps the region registered first instead of the name that sorts first.
        best_name = None
        best_dist = None
        for name, (rlat, rlon, capacity, healthy) in self.regions.items():
            if not healthy or capacity <= 0:
                continue
            d = haversine_km(lat, lon, rlat, rlon)
            if best_dist is None or d < best_dist:
                best_dist = d
                best_name = name
        return "none" if best_name is None else best_name
