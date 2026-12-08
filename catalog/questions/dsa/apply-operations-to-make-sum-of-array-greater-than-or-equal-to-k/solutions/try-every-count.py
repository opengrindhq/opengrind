def min_operations(k: int) -> int:
    best = k - 1
    for copies in range(1, k + 1):
        value = -(-k // copies)  # rounded up
        best = min(best, copies + value - 2)
    return best
