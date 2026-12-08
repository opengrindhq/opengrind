def watering_plants(plants: list[int], capacity: int) -> int:
    water = capacity
    steps = len(plants)
    for i, need in enumerate(plants):
        if water < need:
            # Walk back to the river and out to this plant again.
            steps += 2 * i
            water = capacity
        water -= need
    return steps
