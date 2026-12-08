def results_array(nums: list[int], k: int) -> list[int]:
    results = []
    for start in range(len(nums) - k + 1):
        block = nums[start:start + k]
        one_step_each = all(block[j + 1] == block[j] + 1 for j in range(k - 1))
        results.append(max(block) if one_step_each else -1)
    return results
