def min_capability(nums, k):
    n = len(nums)
    best = None
    for mask in range(1, 1 << n):
        picked = [i for i in range(n) if mask >> i & 1]
        if len(picked) < k:
            continue
        if any(b - a == 1 for a, b in zip(picked, picked[1:])):
            continue
        capability = max(nums[i] for i in picked)
        if best is None or capability < best:
            best = capability
    return best
