def count_distinct_gcds(nums: list[int]) -> int:
    # Wrong on purpose: counts every value that divides some array value, as if any divisor could be a GCD.
    top = max(nums)
    present = bytearray(top + 1)
    for x in nums:
        present[x] = 1
    count = 0
    for d in range(1, top + 1):
        if any(present[d::d]):
            count += 1
    return count
