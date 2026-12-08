def min_moves(nums: list[int], k: int) -> int:
    pos = [i for i, x in enumerate(nums) if x == 1]
    adjusted = [p - j for j, p in enumerate(pos)]
    best = None
    for i in range(len(adjusted) - k + 1):
        window = adjusted[i:i + k]
        mid = window[k // 2]
        cost = sum(abs(x - mid) for x in window)
        if best is None or cost < best:
            best = cost
    return best
