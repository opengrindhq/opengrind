def is_ideal_permutation(nums):
    n = len(nums)
    global_count = 0
    local_count = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            if nums[i] > nums[j]:
                global_count += 1
                # A pair of neighbours belongs to both counts.
                if j == i + 1:
                    local_count += 1
    return global_count == local_count
