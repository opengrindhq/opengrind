import bisect


def find_radius(houses: list[int], heaters: list[int]) -> int:
    # Wrong on purpose: each house only looks at the nearest heater on its left, or the first heater if none is there.
    heaters = sorted(heaters)
    radius = 0
    for house in houses:
        i = bisect.bisect_right(heaters, house) - 1
        distance = house - heaters[i] if i >= 0 else heaters[0] - house
        radius = max(radius, distance)
    return radius
