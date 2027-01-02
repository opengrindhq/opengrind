def find_lonely(nums: list[int]) -> list[int]:
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    lonely = []
    for value in counts:
        below = value - 1
        above = value + 1
        if counts[value] == 1 and below not in counts and above not in counts:
            lonely.append(value)
    return lonely
