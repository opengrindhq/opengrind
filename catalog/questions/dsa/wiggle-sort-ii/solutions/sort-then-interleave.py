def wiggle_sort(nums):
    ordered = sorted(nums)
    n = len(nums)
    half = (n + 1) // 2  # how many values the smaller half holds
    small = half - 1     # next value for an even position: the largest of the smaller half
    large = n - 1        # next value for an odd position: the largest of the larger half
    for i in range(n):
        if i % 2 == 0:
            pick = small  # the place in the sorted copy to take from
            small -= 1
        else:
            pick = large
            large -= 1
        nums[i] = ordered[pick]
