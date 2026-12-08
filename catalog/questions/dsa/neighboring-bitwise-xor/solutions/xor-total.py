def does_valid_array_exist(derived: list[int]) -> bool:
    total = 0
    for bit in derived:
        total ^= bit
    # Every bit of the original is used twice around the ring, so a valid derived array XORs to 0.
    return total == 0
