def minimum_time(nums1, nums2, x):
    if sum(nums1) <= x:
        return 0
    plans = [list(nums1)]  # the values each plan so far leaves
    for second in range(1, len(nums1) + 1):
        longer = []
        for values in plans:
            grown = [value + step for value, step in zip(values, nums2)]
            for pick in range(len(grown)):
                reset = grown[pick]
                left = grown[:]
                left[pick] = 0
                total = sum(left)
                if total <= x:
                    return second
                longer.append(left)
        plans = longer
    return -1
