def min_operations(nums, x):
    n = len(nums)
    prefix = [0]
    for value in nums:
        prefix.append(prefix[-1] + value)

    best = None
    for left in range(n + 1):
        if prefix[left] > x:
            break
        need = x - prefix[left]
        taken_right = 0
        for right in range(n - left + 1):
            if right > 0:
                taken_right += nums[n - right]
            if taken_right == need:
                ops = left + right
                if best is None or ops < best:
                    best = ops
            if taken_right > need:
                break
    return -1 if best is None else best
