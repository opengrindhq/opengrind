def missing_element(nums: list[int], k: int) -> int:
    # Walk the gaps between neighbours, using up missing numbers until the kth one falls inside a gap.
    for i in range(1, len(nums)):
        gap = nums[i] - nums[i - 1] - 1
        if k <= gap:
            return nums[i - 1] + k
        k -= gap
    return nums[-1] + k
