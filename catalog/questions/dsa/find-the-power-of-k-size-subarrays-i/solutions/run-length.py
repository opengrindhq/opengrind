def results_array(nums: list[int], k: int) -> list[int]:
    result = []
    run = 0  # values in a row, ending here, that each step up by exactly one
    for i in range(len(nums)):
        value = nums[i]
        if i > 0 and value == nums[i - 1] + 1:
            run += 1
        else:
            run = 1
        if i >= k - 1:
            result.append(value if run >= k else -1)
    return result
