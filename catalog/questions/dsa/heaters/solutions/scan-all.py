def find_radius(houses: list[int], heaters: list[int]) -> int:
    radius = 0
    for house in houses:
        nearest = min(abs(house - heater) for heater in heaters)
        radius = max(radius, nearest)
    return radius
