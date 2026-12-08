def max_size_slices(slices: list[int]) -> int:
    # Wrong on purpose: takes the largest slice still on the table, removes its two neighbours, and repeats.
    m = len(slices)
    alive = [True] * m
    total = 0
    for _ in range(m // 3):
        i = max((j for j in range(m) if alive[j]), key=lambda j: (slices[j], -j))
        total += slices[i]
        alive[i] = False
        alive[(i - 1) % m] = False
        alive[(i + 1) % m] = False
    return total
