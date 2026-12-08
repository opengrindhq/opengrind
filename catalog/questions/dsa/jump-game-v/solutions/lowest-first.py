def max_jumps(arr: list[int], d: int) -> int:
    n = len(arr)
    best = [1] * n
    for i in sorted(range(n), key=lambda i: arr[i]):
        for step in (1, -1):
            for x in range(1, d + 1):
                j = i + step * x
                if j < 0 or j >= n or arr[j] >= arr[i]:
                    break
                best[i] = max(best[i], 1 + best[j])
    return max(best)
