def longest_subarray(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for skip in range(n):  # try removing each element in turn
        run = 0
        for k in range(n):
            if k == skip:
                continue  # the removed element is skipped, so the 1s on either side join up
            if nums[k] == 1:
                run += 1
                best = max(best, run)
            else:
                run = 0
    return best
