def summary_ranges(nums: list[int]) -> list[str]:
    # Wrong on purpose: a block is measured from its first number, so it stops growing after two.
    out = []
    i = 0
    while i < len(nums):
        start = nums[i]
        end = start
        i += 1
        while i < len(nums) and nums[i] - start <= 1:
            end = nums[i]
            i += 1
        out.append(f"{start}->{end}" if end != start else str(start))
    return out
