def min_capability(nums: list[int], k: int) -> int:
    n = len(nums)
    best = None
    for mask in range(1, 1 << n):
        # Bit i of mask says whether house i is robbed.
        picked = [i for i in range(n) if mask >> i & 1]
        if len(picked) < k:
            continue
        if any(b - a == 1 for a, b in zip(picked, picked[1:])):
            continue  # two of the houses touch
        capability = max(nums[i] for i in picked)
        if best is None or capability < best:
            best = capability
    return best
