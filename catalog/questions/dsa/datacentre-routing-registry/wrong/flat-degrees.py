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
        best_gap = None
        for name, (rlat, rlon, capacity, healthy) in self.regions.items():
            if not healthy or capacity <= 0:
                continue
            # Wrong on purpose: treats degrees as flat map units, as if one degree were the same length everywhere.
            up = rlat - lat
            across = rlon - lon
            gap = up * up + across * across
            if best_name is None or gap < best_gap or (gap == best_gap and name < best_name):
                best_name = name
                best_gap = gap
        return "none" if best_name is None else best_name
