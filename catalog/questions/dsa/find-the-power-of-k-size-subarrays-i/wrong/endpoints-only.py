def results_array(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: only compares the first and last value of each block.
    result = []
    for start in range(len(nums) - k + 1):
        first, last = nums[start], nums[start + k - 1]
        if last == first + k - 1:
            result.append(last)
        else:
            result.append(-1)
    return result
