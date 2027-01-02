def min_moves(nums: list[int], k: int) -> int:
    pos = [p for p, x in enumerate(nums) if x == 1]
    # The one at position p has j ones before it, so the other p - j cells before it are zeros.
    zeros = [p - j for j, p in enumerate(pos)]
    best = None
    for i in range(len(zeros) - k + 1):
        group = zeros[i:i + k]
        level = group[k // 2]  # the middle one stays where it is
        gaps = [abs(z - level) for z in group]  # swaps each one needs
        cost = sum(gaps)
        if best is None or cost < best:
            best = cost
    return best
