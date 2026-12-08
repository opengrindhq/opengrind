def find_best_value(arr: list[int], target: int) -> int:
    best_value, best_gap = 0, None
    for value in range(0, max(arr) + 1):
        total = sum(min(a, value) for a in arr)
        gap = abs(total - target)
        if best_gap is None or gap < best_gap:
            best_value, best_gap = value, gap
    return best_value
