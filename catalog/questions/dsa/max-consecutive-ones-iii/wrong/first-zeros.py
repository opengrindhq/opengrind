def longest_ones(nums: list[int], k: int) -> int:
    # Wrong on purpose: turns the first k zeros, then measures the longest run of ones.
    flipped = list(nums)
    left = k
    for i, value in enumerate(flipped):
        if value == 0 and left > 0:
            flipped[i] = 1
            left -= 1
    best = run = 0
    for value in flipped:
        run = run + 1 if value == 1 else 0
        best = max(best, run)
    return best
