def count_subarrays(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts subarrays where any value, not only the largest, appears k times.
    n = len(nums)
    total = 0
    for start in range(n):
        seen = {}
        hit = False
        for end in range(start, n):
            seen[nums[end]] = seen.get(nums[end], 0) + 1
            if seen[nums[end]] >= k:
                hit = True
            if hit:
                total += 1
    return total
