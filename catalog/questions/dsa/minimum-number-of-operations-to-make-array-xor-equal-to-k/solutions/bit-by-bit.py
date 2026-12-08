def min_operations(nums, k):
    operations = 0
    for bit in range(20):
        ones = sum((x >> bit) & 1 for x in nums)
        if ones % 2 != (k >> bit) & 1:
            operations += 1
    return operations
