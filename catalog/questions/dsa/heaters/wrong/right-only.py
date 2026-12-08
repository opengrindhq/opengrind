import bisect


def find_radius(houses: list[int], heaters: list[int]) -> int:
    # Wrong on purpose: each house only looks at the nearest heater on its right, or the last heater if none is there.
    heaters = sorted(heaters)
    radius = 0
    for house in houses:
        i = bisect.bisect_left(heaters, house)
        distance = heaters[i] - house if i < len(heaters) else house - heaters[-1]
        radius = max(radius, distance)
    return radius
