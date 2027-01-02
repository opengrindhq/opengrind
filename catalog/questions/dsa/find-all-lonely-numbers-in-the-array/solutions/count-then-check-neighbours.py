def find_lonely(nums: list[int]) -> list[int]:
    counts = {}
    for x in nums:
        seen = counts.get(x, 0) + 1
        counts[x] = seen
    lonely = []
    for value in counts:
        copies = counts[value]
        below = value - 1
        above = value + 1
        if copies == 1 and below not in counts and above not in counts:
            lonely.append(value)
    return lonely
