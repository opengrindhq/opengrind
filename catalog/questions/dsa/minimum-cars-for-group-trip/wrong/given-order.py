def min_cars(people: int, capacities: list[int]) -> int:
    # Wrong on purpose: fill cars in the order they are listed, without sorting.
    seated = 0
    cars = 0
    for cap in capacities:
        if seated >= people:
            break
        seated += cap
        cars += 1
    return cars
