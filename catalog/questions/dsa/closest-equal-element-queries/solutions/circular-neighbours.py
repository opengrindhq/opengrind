def solve_queries(nums: list[int], queries: list[int]) -> list[int]:
    n = len(nums)
    positions = {}
    for i, value in enumerate(nums):
        positions.setdefault(value, []).append(i)
    best = [-1] * n
    for group in positions.values():
        m = len(group)
        if m < 2:
            continue
        for t, i in enumerate(group):
            forward = (group[(t + 1) % m] - i) % n
            backward = (i - group[t - 1]) % n  # group[-1] wraps around to the last index of the group
            best[i] = min(forward, backward)
    return [best[q] for q in queries]
