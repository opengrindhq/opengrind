def results_array(nums: list[int], k: int) -> list[int]:
    results = []
    streak = 0  # how many values in a row, ending here, each rose by exactly one
    for i, value in enumerate(nums):
        streak = streak + 1 if i > 0 and value == nums[i - 1] + 1 else 1
        if i >= k - 1:
            results.append(value if streak >= k else -1)
    return results
