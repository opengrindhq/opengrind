def min_absorbed_energy(first: list[int], second: list[int]) -> int:
    # Wrong on purpose: pair the values in the order they were given.
    return sum(abs(x - y) for x, y in zip(first, second))
