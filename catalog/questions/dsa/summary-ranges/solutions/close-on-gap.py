def summary_ranges(nums: list[int]) -> list[str]:
    out = []
    start = 0
    for i in range(len(nums)):
        first, last = nums[start], nums[i]
        wanted = last + 1
        if i + 1 == len(nums) or nums[i + 1] != wanted:
            out.append(str(first) if first == last else f"{first}->{last}")
            start = i + 1
    return out
