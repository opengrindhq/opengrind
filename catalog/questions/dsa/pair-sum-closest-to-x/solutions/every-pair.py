def closest_pair_sum(arr: list[int], x: int) -> list[int]:
    n = len(arr)
    best = None
    best_gap = None
    for i in range(n - 1):
        for j in range(i + 1, n):
            total = arr[i] + arr[j]
            gap = abs(total - x)
            if best_gap is None or gap < best_gap:
                best_gap = gap
                best = [arr[i], arr[j]]
    return best
