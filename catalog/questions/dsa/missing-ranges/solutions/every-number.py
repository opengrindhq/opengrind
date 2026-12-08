def find_missing_ranges(nums: list[int], lower: int, upper: int) -> list[list[int]]:
    present = set(nums)
    out = []
    start = None
    for x in range(lower, upper + 1):
        if x in present:
            if start is not None:
                out.append([start, x - 1])
                start = None
        elif start is None:
            start = x
    if start is not None:
        out.append([start, upper])
    return out
