def wiggle_sort(nums):
    # Sort a copy with a plain bubble sort, then lay the two halves out from the largest value down.
    n = len(nums)
    ordered = list(nums)
    for end in range(n - 1, 0, -1):
        for i in range(end):
            if ordered[i] > ordered[i + 1]:
                ordered[i], ordered[i + 1] = ordered[i + 1], ordered[i]
    half = (n + 1) // 2  # how many values the smaller half holds
    small = half - 1
    large = n - 1
    for i in range(n):
        if i % 2 == 0:
            pick = small  # the place in the sorted copy to take from
            small -= 1
        else:
            pick = large
            large -= 1
        nums[i] = ordered[pick]
