def longest_consecutive(nums: list[int]) -> int:
    present = set(nums)
    best = 0
    for start in present:
        length = 1
        while start + length in present:
            length += 1
        best = max(best, length)
    return best
