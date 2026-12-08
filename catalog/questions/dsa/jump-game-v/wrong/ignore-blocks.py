def max_jumps(arr: list[int], d: int) -> int:
    n = len(arr)
    best = [1] * n
    for i in sorted(range(n), key=lambda i: arr[i]):
        for j in range(max(0, i - d), min(n, i + d + 1)):
            if j != i and arr[j] < arr[i]:
                best[i] = max(best[i], 1 + best[j])
    return max(best)
