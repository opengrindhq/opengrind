def beautiful_subsets(nums: list[int], k: int) -> int:
    n = len(nums)
    count = 0
    # Each mask is one subset: bit i says whether position i is in it.
    for mask in range(1, 1 << n):
        picked = [nums[i] for i in range(n) if (mask >> i) & 1]
        clash = any(abs(a - b) == k for i, a in enumerate(picked) for b in picked[i + 1:])
        if not clash:
            count += 1
    return count
