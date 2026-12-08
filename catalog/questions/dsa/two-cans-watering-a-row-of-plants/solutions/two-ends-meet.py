def minimum_refill(plants: list[int], capacity_a: int, capacity_b: int) -> int:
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
    if left == right:
        # Both reach the last plant: the can with more water waters it, and Ann wins a tie.
        need = plants[left]
        if water_a >= water_b:
            if water_a < need:
                refills += 1
        elif water_b < need:
            refills += 1
    return refills
