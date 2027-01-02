def max_weighted_sum(arr: list[int]) -> int:
    n = len(arr)
    total = 0
    for i, v in enumerate(arr):
        total += v * (i + 1)
    # gain[k]: the largest gain from swaps among the first k values
    gain = [0] * (n + 1)
    for k in range(2, n + 1):
        before, value = arr[k - 2], arr[k - 1]
        change = before - value  # what swapping the last two adds
        rest = gain[k - 2]  # that swap uses both of them
        swap = rest + max(0, change)
        leave = gain[k - 1]
        gain[k] = max(leave, swap)
    return total + gain[n]
