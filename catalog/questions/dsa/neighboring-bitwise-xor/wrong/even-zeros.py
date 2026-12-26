def does_valid_array_exist(derived: list[int]) -> bool:
    # Wrong on purpose: counts the zeros, but only a 1 changes the next bit.
    return derived.count(0) % 2 == 0
