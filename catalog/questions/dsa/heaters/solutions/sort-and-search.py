import bisect


def find_radius(houses: list[int], heaters: list[int]) -> int:
    heaters = sorted(heaters)
    radius = 0
    for house in houses:
        i = bisect.bisect_left(heaters, house)
        # The nearest heater is either the first one at or past the house, or the one just before it.
        nearest = None
        if i < len(heaters):
            nearest = heaters[i] - house
        if i > 0:
            gap = house - heaters[i - 1]
            nearest = gap if nearest is None else min(nearest, gap)
        radius = max(radius, nearest)
    return radius
