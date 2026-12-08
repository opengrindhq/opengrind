def find_missing_ranges(nums: list[int], lower: int, upper: int) -> list[list[int]]:
    # Wrong on purpose: a gap of exactly one missing number is dropped.
    out = []
    want = lower
    for num in nums:
        if num - want >= 2:
            out.append([want, num - 1])
        want = num + 1
    if upper - want >= 1:
        out.append([want, upper])
    return out
