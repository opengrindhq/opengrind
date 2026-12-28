def watering_plants(plants: list[int], capacity: int) -> int:
    water = capacity
    steps = len(plants)
    for i, need in enumerate(plants):
        if water < need:
            # i steps back to the river, and i more to be where we were.
            extra = 2 * i
            steps += extra
            water = capacity
        water -= need
    return steps
