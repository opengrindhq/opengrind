def count_routes(locations: list[int], start: int, finish: int, fuel: int) -> int:
    def walks(city: int, fuel_left: int) -> int:
        total = 1 if city == finish else 0  # the route that stops here
        for other in range(len(locations)):
            cost = abs(locations[city] - locations[other])
            if other != city and cost <= fuel_left:
                total += walks(other, fuel_left - cost)
        return total

    return walks(start, fuel) % (10**9 + 7)
