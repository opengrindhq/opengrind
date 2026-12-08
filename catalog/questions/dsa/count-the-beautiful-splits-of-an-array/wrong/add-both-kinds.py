def beautiful_splits(nums: list[int]) -> int:
    # Wrong on purpose: the two kinds of cut are counted apart and added, so a cut of both kinds counts twice.
    n = len(nums)
    if n < 3:
        return 0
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
    first_kind = [z[a] >= a for a in range(n)]
    first_count = 0
    second_count = 0
    for d in range(1, n - 1):
        run = 0
        for a in range(n - d - 1, 0, -1):
            run = run + 1 if nums[a] == nums[a + d] else 0
            if run >= d:
                second_count += 1
            if first_kind[a] and d >= a:
                first_count += 1
    return first_count + second_count
