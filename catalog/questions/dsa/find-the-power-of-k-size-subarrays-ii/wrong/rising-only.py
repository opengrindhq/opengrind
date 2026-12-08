def results_array(nums: list[int], k: int) -> list[int]:
    results = []
    run = 0
    for i, value in enumerate(nums):
        # Wrong on purpose: the run only has to keep going up, not go up by exactly one.
        run = run + 1 if i > 0 and value > nums[i - 1] else 1
        if i >= k - 1:
            results.append(value if run >= k else -1)
    return results
