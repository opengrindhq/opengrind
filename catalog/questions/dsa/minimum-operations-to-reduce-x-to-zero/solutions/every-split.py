def min_operations(nums, x):
    n = len(nums)
    prefix = [0]  # prefix[k] is the sum of the first k values
    for value in nums:
        prefix.append(prefix[-1] + value)

    best = None
    for left in range(n + 1):
        if prefix[left] > x:
            break
        start = left  # what is left over starts here
        need = x - prefix[left]
        taken_right = 0
        for right in range(n - start + 1):
            first_right = n - right  # the values from here on are taken from the right
            if right > 0:
                taken_right += nums[first_right]
            if taken_right == need:
                ops = left + right
                if best is None or ops < best:
                    best = ops
            if taken_right > need:
                break
    return -1 if best is None else best
