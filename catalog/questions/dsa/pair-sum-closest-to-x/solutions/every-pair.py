def closest_pair_sum(arr: list[int], x: int) -> list[int]:
    best = None
    best_gap = None
    for i in range(len(arr)):
        for j in range(i + 1, len(arr)):
            gap = abs(arr[i] + arr[j] - x)
            if best_gap is None or gap < best_gap:
                best_gap = gap
                best = [arr[i], arr[j]]
    return best
