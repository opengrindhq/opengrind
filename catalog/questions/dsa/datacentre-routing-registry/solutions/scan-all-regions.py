import math

EARTH_RADIUS_KM = 6371.0


def haversine_km(lat1, lon1, lat2, lon2):
    p1, p2 = math.radians(lat1), math.radians(lat2)
    dp = p2 - p1
    dl = math.radians(lon2 - lon1)
    north_south = math.sin(dp / 2) ** 2
    across = math.sin(dl / 2) ** 2
    # East-west gaps shrink toward the poles.
    shrink = math.cos(p1) * math.cos(p2)
    east_west = shrink * across
    # Rounding can push the sum just past 1 for opposite points.
    a = min(1.0, north_south + east_west)
    return 2 * EARTH_RADIUS_KM * math.asin(math.sqrt(a))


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
        best_name = None
        best_distance = None
        for name, (rlat, rlon, capacity, healthy) in self.regions.items():
            if not healthy or capacity <= 0:
                continue
            distance = haversine_km(lat, lon, rlat, rlon)
            if (best_name is None or distance < best_distance
                    or (distance == best_distance and name < best_name)):
                best_name = name
                best_distance = distance
        return "none" if best_name is None else best_name
