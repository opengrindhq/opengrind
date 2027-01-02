def minimum_time(nums1, nums2, x):
    values = list(nums1)
    if sum(values) <= x:
        return 0
    for second in range(1, 3 * len(nums1) + 3):
        grown = [v + step for v, step in zip(values, nums2)]
        biggest = max(range(len(grown)), key=lambda i: grown[i])
        reset = grown[biggest]
        values = grown[:]
        values[biggest] = 0
        total = sum(values)
        if total <= x:
            return second
    return -1
