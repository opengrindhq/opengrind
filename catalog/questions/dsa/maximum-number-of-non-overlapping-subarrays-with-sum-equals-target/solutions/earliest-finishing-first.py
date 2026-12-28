def max_non_overlapping(nums: list[int], target: int) -> int:
    # Running totals since the last pick. The empty total 0 starts the first subarray.
    seen = {0}
    total = 0
    count = 0
    for x in nums:
        total += x
        need = total - target
        if need in seen:
            count += 1
            seen.clear()
        seen.add(total)
    return count
