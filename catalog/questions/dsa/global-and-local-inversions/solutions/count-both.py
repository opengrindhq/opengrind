def is_ideal_permutation(nums):
    n = len(nums)
    global_count = 0
    for i in range(n):
        for j in range(i + 1, n):
            if nums[i] > nums[j]:
                global_count += 1
    local_count = sum(1 for i in range(n - 1) if nums[i] > nums[i + 1])
    return global_count == local_count
