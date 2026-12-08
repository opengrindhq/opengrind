def does_valid_array_exist(derived: list[int]) -> bool:
    # Wrong on purpose: counts the zeros, when the ones decide the answer.
    return derived.count(0) % 2 == 0
