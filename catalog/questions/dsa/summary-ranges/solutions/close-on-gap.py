def summary_ranges(nums: list[int]) -> list[str]:
    out = []
    start = 0
    for i in range(len(nums)):
        if i + 1 == len(nums) or nums[i + 1] != nums[i] + 1:
            first, last = nums[start], nums[i]
            out.append(str(first) if first == last else f"{first}->{last}")
            start = i + 1
    return out
