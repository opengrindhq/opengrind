def count_subarrays(nums: list[int], k: int) -> int:
    top = max(nums)
    n = len(nums)
    total = 0
    for start in range(n):
        copies = 0
        found = 0
        for end in range(start, n):
            if nums[end] == top:
                copies += 1
            if copies >= k:
                found += 1
        total += found
    return total
