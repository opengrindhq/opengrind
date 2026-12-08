def subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: remembers which running totals were seen, not how many times.
    seen = {0}
    total = 0
    count = 0
    for x in nums:
        total += x
        if total - k in seen:
            count += 1
        seen.add(total)
    return count
