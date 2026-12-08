def number_of_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: each element pairs only with the nearest earlier equal value.
    total = len(nums)
    last_seen = {}
    for j, x in enumerate(nums):
        if x in last_seen:
            i = last_seen[x]
            if max(nums[i:j + 1]) == x:
                total += 1
        last_seen[x] = j
    return total
