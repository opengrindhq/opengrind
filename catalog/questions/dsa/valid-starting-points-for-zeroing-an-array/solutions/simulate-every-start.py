def count_valid_selections(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for start in range(n):
        if nums[start] != 0:
            continue
        for direction in (1, -1):
            work = nums[:]
            curr, step = start, direction
            while 0 <= curr < n:
                if work[curr] == 0:
                    curr += step
                else:
                    work[curr] -= 1
                    step = -step
                    curr += step
            if not any(work):
                count += 1
    return count
