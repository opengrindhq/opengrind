def results_array(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: equal neighbours count as going up.
    result = []
    for start in range(len(nums) - k + 1):
        end = start + k - 1
        block = nums[start:end + 1]
        if all(block[j] <= block[j + 1] for j in range(k - 1)):
            score = block[-1]
        else:
            score = -1
        result.append(score)
    return result
