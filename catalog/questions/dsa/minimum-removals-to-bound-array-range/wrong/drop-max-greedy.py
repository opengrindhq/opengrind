def min_removals(arr: list[int], k: int) -> int:
    # Wrong on purpose: keeps removing the largest value until the range is at most k.
    values = sorted(arr)
    removed = 0
    while values and values[-1] - values[0] > k:
        largest = values.pop()
        removed += 1
    return removed
