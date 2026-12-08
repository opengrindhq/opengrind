def max_frequency(nums, k, num_operations):
    best = 0
    for target in range(min(nums) - k, max(nums) + k + 1):
        # Scan every element: how many can reach the target, and how many already equal it.
        window = sum(1 for v in nums if abs(v - target) <= k)
        equal = nums.count(target)
        best = max(best, min(equal + num_operations, window))
    return best
