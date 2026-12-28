def max_non_overlapping(nums: list[int], target: int) -> int:
    # Wrong on purpose: the running totals are never cleared after a match, so later subarrays can reach back over picked ones.
    seen = {0}
    total = 0
    count = 0
    for x in nums:
        total += x
        need = total - target
        if need in seen:
            count += 1
        seen.add(total)
    return count
