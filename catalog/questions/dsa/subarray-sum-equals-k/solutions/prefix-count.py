def subarray_sum(nums: list[int], k: int) -> int:
    seen = {0: 1}  # how many times each running total has come up; the empty start counts once
    total = 0
    count = 0
    for x in nums:
        total += x
        count += seen.get(total - k, 0)
        seen[total] = seen.get(total, 0) + 1
    return count
