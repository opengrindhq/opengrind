def max_size_slices(slices: list[int]) -> int:
    m = len(slices)
    if m == 0:
        return 0
    best = 0
    # Try every slice as this round's pick, then play every game on the slices left.
    for first in range(m):
        size = slices[first]
        alice = (first - 1) % m
        bob = (first + 1) % m
        # What is left, clockwise, starting just after Bob's slice.
        left = [slices[(first + k) % m] for k in range(2, m - 1)]
        rest = max_size_slices(left)
        total = size + rest
        best = max(best, total)
    return best
