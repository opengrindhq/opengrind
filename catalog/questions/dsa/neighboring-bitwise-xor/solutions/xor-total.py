def does_valid_array_exist(derived: list[int]) -> bool:
    # Suppose the first bit of the original is 0. total is always the bit the walk has reached.
    total = 0
    for entry in derived:
        total ^= entry
    # The closing entry leads back to the first bit, so the walk must end on 0 again.
    return total == 0
