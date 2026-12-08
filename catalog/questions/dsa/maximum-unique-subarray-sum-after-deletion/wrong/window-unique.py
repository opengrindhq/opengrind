def max_sum(nums: list[int]) -> int:
    # Wrong on purpose: slides a window over the original list and never deletes anything inside it.
    best = max(nums)
    seen: set[int] = set()
    left, total = 0, 0
    for value in nums:
        while value in seen:
            seen.remove(nums[left])
            total -= nums[left]
            left += 1
        seen.add(value)
        total += value
        best = max(best, total)
    return best
