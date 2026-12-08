def maximum_unique_subarray(nums):
    # Wrong on purpose: reports the sum of the longest run without repeats, not the heaviest one.
    inside = set()
    left = 0
    total = 0
    best_length = 0
    best_sum = 0
    for x in nums:
        while x in inside:
            inside.remove(nums[left])
            total -= nums[left]
            left += 1
        inside.add(x)
        total += x
        if len(inside) > best_length:
            best_length = len(inside)
            best_sum = total
    return best_sum
