def find_radius(houses: list[int], heaters: list[int]) -> int:
    radius = 0
    for house in houses:
        nearest = float("inf")
        for heater in heaters:
            distance = abs(house - heater)
            nearest = min(nearest, distance)
        radius = max(radius, nearest)
    return radius
