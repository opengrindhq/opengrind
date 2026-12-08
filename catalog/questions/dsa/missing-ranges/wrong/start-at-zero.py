def find_missing_ranges(nums: list[int], lower: int, upper: int) -> list[list[int]]:
    # Wrong on purpose: the expectation starts at zero, so missing numbers below zero are never reported.
    out = []
    want = 0
    for num in nums:
        if num > want:
            out.append([want, num - 1])
        want = num + 1
    if want <= upper:
        out.append([want, upper])
    return out
