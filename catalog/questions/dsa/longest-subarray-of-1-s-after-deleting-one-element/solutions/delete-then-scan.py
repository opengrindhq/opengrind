def longest_subarray(nums: list[int]) -> int:
    best = 0
    for skip in range(len(nums)):  # try removing each element in turn
        run = 0
        longest = 0  # the longest run of 1s left by this removal
        for k in range(len(nums)):
            if k == skip:
                continue  # the removed element is skipped, so the 1s on either side join up
            if nums[k] == 1:
                run += 1
                longest = max(longest, run)
            else:
                run = 0
        best = max(best, longest)
    return best
