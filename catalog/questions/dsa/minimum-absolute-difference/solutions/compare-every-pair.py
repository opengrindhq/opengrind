def minimum_abs_difference(arr: list[int]) -> list[list[int]]:
    n = len(arr)
    best = min(abs(arr[i] - arr[j]) for i in range(n) for j in range(i + 1, n))
    return sorted(
        [min(arr[i], arr[j]), max(arr[i], arr[j])]
        for i in range(n)
        for j in range(i + 1, n)
        if abs(arr[i] - arr[j]) == best
    )
