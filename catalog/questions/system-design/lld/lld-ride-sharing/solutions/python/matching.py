class NearestDriver:
    """The nearest free driver along the grid, and on a tie the name that comes first."""

    def pick(self, free, x, y):
        return min(free, key=lambda driver: (driver.distance_to(x, y), driver.name), default=None)
