def max_circular_sum(arr: list[int]) -> int:
    # Wrong on purpose: keep the sorted order and add up the circular gaps.
    values = sorted(arr)
    n = len(values)
    return sum(abs(values[i] - values[(i + 1) % n]) for i in range(n))
