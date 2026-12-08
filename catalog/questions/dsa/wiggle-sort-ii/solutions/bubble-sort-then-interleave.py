def wiggle_sort(nums):
    # Sort with a plain bubble sort, then lay the two halves out from the largest value down.
    n = len(nums)
    for end in range(n - 1, 0, -1):
        for i in range(end):
            if nums[i] > nums[i + 1]:
                nums[i], nums[i + 1] = nums[i + 1], nums[i]
    ordered = list(nums)
    small = (n + 1) // 2 - 1
    large = n - 1
    for i in range(n):
        if i % 2 == 0:
            nums[i] = ordered[small]
            small -= 1
        else:
            nums[i] = ordered[large]
            large -= 1
