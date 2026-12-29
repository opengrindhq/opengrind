def min_xor(nums: list[int]) -> int:
    ordered = sorted(nums)
    best = None
    for i in range(len(ordered) - 1):
        low = ordered[i]
        high = ordered[i + 1]
        value = low ^ high
        if best is None or value < best:
            best = value
    return best
