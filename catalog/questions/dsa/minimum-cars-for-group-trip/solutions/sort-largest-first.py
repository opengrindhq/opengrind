def min_cars(people: int, capacities: list[int]) -> int:
    seated = 0
    cars = 0
    for cap in sorted(capacities, reverse=True):
        if seated >= people:
            break
        seated += cap
        cars += 1
    return cars
