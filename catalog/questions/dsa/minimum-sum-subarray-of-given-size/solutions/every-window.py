def min_window_sum(arr: list[int], k: int) -> int:
    best = None
    for start in range(len(arr) - k + 1):
        total = sum(arr[j] for j in range(start, start + k))  # every value of this group, from scratch
        if best is None or total < best:
            best = total
    return best
