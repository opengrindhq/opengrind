def min_removals(arr: list[int], k: int) -> int:
    # Wrong on purpose: repeatedly drops the largest value until the range fits.
    values = sorted(arr)
    removed = 0
    while values and values[-1] - values[0] > k:
        values.pop()
        removed += 1
    return removed
