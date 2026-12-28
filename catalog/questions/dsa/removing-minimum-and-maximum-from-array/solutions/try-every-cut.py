def minimum_deletions(nums: list[int]) -> int:
    n = len(nums)
    low, high = min(nums), max(nums)
    best = n
    for front in range(n + 1):
        works = []  # with this front cut, the back cuts that clear both values
        for back in range(n + 1 - front):
            removed = nums[:front] + nums[n - back:]
            if low in removed and high in removed:
                works.append(back)
                best = min(best, front + back)
    return best
