def array_pair_sum(nums: list[int]) -> int:
    # Wrong on purpose: pairs the smallest with the largest, working inward.
    ordered = sorted(nums)
    left, right = 0, len(ordered) - 1
    total = 0
    while left < right:
        smaller = min(ordered[left], ordered[right])
        larger = max(ordered[left], ordered[right])
        total += smaller
        left += 1
        right -= 1
    return total
