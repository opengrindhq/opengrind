def magnet_equilibria(positions: list[int]) -> list[float]:
    # Wrong on purpose: assume the balance point of each gap is its middle.
    return [(positions[i] + positions[i + 1]) / 2 for i in range(len(positions) - 1)]
