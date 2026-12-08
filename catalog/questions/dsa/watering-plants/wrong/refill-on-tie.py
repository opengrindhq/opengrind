def watering_plants(plants: list[int], capacity: int) -> int:
    # Wrong on purpose: refills when the can holds no more than the next plant needs, even if it holds exactly enough.
    water = capacity
    steps = len(plants)
    for i, need in enumerate(plants):
        if water <= need:
            steps += 2 * i
            water = capacity
        water -= need
    return steps
