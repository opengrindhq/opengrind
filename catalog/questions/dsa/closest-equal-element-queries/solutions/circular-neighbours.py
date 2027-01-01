def solve_queries(nums: list[int], queries: list[int]) -> list[int]:
    n = len(nums)
    positions = {}
    for index, value in enumerate(nums):
        positions.setdefault(value, []).append(index)
    best = [-1] * n
    for group in positions.values():
        m = len(group)
        if m < 2:
            continue
        for t, i in enumerate(group):
            after = group[(t + 1) % m]
            before = group[t - 1]  # group[-1] wraps around to the last index of the group
            forward = (after - i) % n
            backward = (i - before) % n
            best[i] = min(forward, backward)
    return [best[q] for q in queries]
