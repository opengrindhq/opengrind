def max_frequency(nums, k, num_operations):
    top = max(nums)
    count = [0] * (top + 1)
    for value in nums:
        count[value] += 1
    # at_most[v] is how many elements are at most v, for 0 <= v <= top.
    at_most = [0] * (top + 1)
    running = 0
    for v in range(top + 1):
        running += count[v]
        at_most[v] = running
    best = 0
    for target in range(min(nums) - k, top + k + 1):
        high = min(target + k, top)
        if high < 0:
            continue
        low = target - k - 1
        window = at_most[high] - (at_most[low] if low >= 0 else 0)
        equal = count[target] if 0 <= target <= top else 0
        best = max(best, min(equal + num_operations, window))
    return best
