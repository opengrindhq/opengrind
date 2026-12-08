def results_array(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: only checks that each block goes up, not that it goes up by one.
    result = []
    for start in range(len(nums) - k + 1):
        block = nums[start:start + k]
        if all(block[j] < block[j + 1] for j in range(k - 1)):
            result.append(block[-1])
        else:
            result.append(-1)
    return result
