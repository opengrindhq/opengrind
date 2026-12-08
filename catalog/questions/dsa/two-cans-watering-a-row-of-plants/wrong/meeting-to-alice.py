def minimum_refill(plants: list[int], capacity_a: int, capacity_b: int) -> int:
    # Wrong on purpose: when both reach the same plant, Ann always waters it, ignoring who has more water.
    left, right = 0, len(plants) - 1
    water_a, water_b = capacity_a, capacity_b
    refills = 0
    while left < right:
        if water_a < plants[left]:
            water_a = capacity_a
            refills += 1
        water_a -= plants[left]
        left += 1
        if water_b < plants[right]:
            water_b = capacity_b
            refills += 1
        water_b -= plants[right]
        right -= 1
    if left == right and water_a < plants[left]:
        refills += 1
    return refills
