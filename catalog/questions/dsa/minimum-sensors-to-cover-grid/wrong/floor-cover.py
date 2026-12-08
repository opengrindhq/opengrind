def min_sensors(n: int, m: int, k: int) -> int:
    # Wrong on purpose: rounds each side down, so partial blocks at the edges are dropped.
    side = 2 * k + 1
    return (n // side) * (m // side)
