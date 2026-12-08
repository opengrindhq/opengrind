def count_bowl_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: only looks at bowls of length 3 and 4.
    n = len(nums)
    count = 0
    for left in range(n):
        for right in range(left + 2, min(n, left + 4)):
            if max(nums[left + 1:right]) < min(nums[left], nums[right]):
                count += 1
    return count
