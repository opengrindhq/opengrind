def beautiful_splits(nums: list[int]) -> int:
    n = len(nums)
    if n < 3:
        return 0
    # z[i]: length of the common prefix of nums and nums[i:]
    z = [0] * n
    z[0] = n
    left, right = 0, 0
    for i in range(1, n):
        if i < right:
            z[i] = min(right - i, z[i - left])
        while i + z[i] < n and nums[z[i]] == nums[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    # first_kind[a]: the first a elements are a prefix of the rest (the rule for nums1 needs a <= the middle length)
    first_kind = [z[a] >= a for a in range(n)]
    count = 0
    # d is the length of nums2. run counts how many positions in a row the array matches its copy shifted by d.
    for d in range(1, n - 1):
        run = 0
        for a in range(n - d - 1, 0, -1):
            run = run + 1 if nums[a] == nums[a + d] else 0
            # Counted once even when both rules hold.
            if run >= d or (first_kind[a] and d >= a):
                count += 1
    return count
