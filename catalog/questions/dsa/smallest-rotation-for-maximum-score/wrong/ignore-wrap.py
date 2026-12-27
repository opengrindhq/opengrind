def best_rotation(nums: list[int]) -> int:
    # Wrong on purpose: a run of blocked rotations that wraps past the end is dropped.
    n = len(nums)
    marks = [0] * (n + 1)
    for i, value in enumerate(nums):
        if value == 0:
            continue
        start = (i - value + 1) % n
        after = i + 1
        if start <= i:
            marks[start] += 1
            marks[after] -= 1
    blocked, best_k, fewest = 0, 0, None
    for k in range(n):
        blocked += marks[k]
        if fewest is None or blocked < fewest:
            best_k, fewest = k, blocked
    return best_k
