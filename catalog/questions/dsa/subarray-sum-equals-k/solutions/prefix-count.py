def subarray_sum(nums: list[int], k: int) -> int:
    seen = {0: 1}  # how many times each running total has come up; the empty start counts once
    total = 0
    count = 0
    for x in nums:
        total += x
        need = total - k  # the total just before a piece that ends here and sums to k
        found = seen.get(need, 0)
        count += found
        seen[total] = seen.get(total, 0) + 1
    return count
