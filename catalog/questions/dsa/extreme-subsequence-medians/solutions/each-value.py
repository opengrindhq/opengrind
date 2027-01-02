def extreme_medians(nums: list[int], k: int) -> list[int]:
    s = sorted(nums)
    n = len(s)
    below = (k - 1) // 2  # how many chosen values come before the median
    above = k - 1 - below  # how many come after it
    possible: list[int] = []  # the values that can be a median, smallest first
    for p in range(n):
        before = p
        after = n - 1 - p
        if before >= below and after >= above:
            possible.append(s[p])
    return [possible[-1], possible[0]]
