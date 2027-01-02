def max_weighted_sum(arr: list[int]) -> int:
    # Wrong on purpose: swap the pair with the biggest gain first, then the next biggest that is still free.
    total = 0
    for i, v in enumerate(arr):
        total += v * (i + 1)
    used = [False] * len(arr)
    for i in sorted(range(len(arr) - 1), key=lambda i: arr[i + 1] - arr[i]):
        change = arr[i] - arr[i + 1]
        if change > 0 and not used[i] and not used[i + 1]:
            total += change
            used[i] = used[i + 1] = True
    return total
