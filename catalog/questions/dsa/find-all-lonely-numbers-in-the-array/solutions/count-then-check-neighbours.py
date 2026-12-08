def find_lonely(nums: list[int]) -> list[int]:
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    return [x for x, times in counts.items() if times == 1 and counts.get(x - 1, 0) == 0 and counts.get(x + 1, 0) == 0]
