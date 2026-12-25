def minimum_abs_difference(arr: list[int]) -> list[list[int]]:
    n = len(arr)
    best = abs(arr[0] - arr[1])
    for i in range(n - 1):
        for j in range(i + 1, n):
            low = min(arr[i], arr[j])
            high = max(arr[i], arr[j])
            gap = high - low
            best = min(best, gap)
    pairs = []
    for i in range(n - 1):
        for j in range(i + 1, n):
            low = min(arr[i], arr[j])
            high = max(arr[i], arr[j])
            gap = high - low
            if gap == best:
                pairs.append([low, high])
    return sorted(pairs)
