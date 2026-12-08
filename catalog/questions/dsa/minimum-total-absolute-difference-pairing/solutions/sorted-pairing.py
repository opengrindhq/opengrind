def min_absorbed_energy(first: list[int], second: list[int]) -> int:
    a = sorted(first)
    b = sorted(second)
    return sum(abs(x - y) for x, y in zip(a, b))
