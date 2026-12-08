def rotate(nums: list[int], k: int) -> None:
    # Wrong on purpose: the count is never reduced to fit the list, so a count past the length cuts in the wrong place.
    cut = len(nums) - k
    nums[:] = nums[cut:] + nums[:cut]
