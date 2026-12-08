def minimum_time(nums1, nums2, x):
    values = list(nums1)
    if sum(values) <= x:
        return 0
    for second in range(1, 3 * len(nums1) + 3):
        values = [v + step for v, step in zip(values, nums2)]
        biggest = max(range(len(values)), key=lambda i: values[i])
        values[biggest] = 0
        if sum(values) <= x:
            return second
    return -1
