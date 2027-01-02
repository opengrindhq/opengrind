def extreme_medians(nums: list[int], k: int) -> list[int]:
    s = sorted(nums)
    n = len(s)
    below = (k - 1) // 2  # how many chosen values come before the median
    above = k - 1 - below  # how many come after it
    smallest = s[below]
    largest = s[n - 1 - above]
    return [largest, smallest]
