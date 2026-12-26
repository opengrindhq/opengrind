def results_array(nums: list[int], k: int) -> list[int]:
    result = []
    for start in range(len(nums) - k + 1):
        end = start + k - 1
        score = nums[end]
        for i in range(start + 1, end + 1):
            step = nums[i] - nums[i - 1]
            if step != 1:
                score = -1
                break
        result.append(score)
    return result
