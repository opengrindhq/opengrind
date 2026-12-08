def find_missing_ranges(nums: list[int], lower: int, upper: int) -> list[list[int]]:
    out = []
    want = lower
    for num in nums:
        if num > want:
            out.append([want, num - 1])
        want = num + 1
    if want <= upper:
        out.append([want, upper])
    return out
