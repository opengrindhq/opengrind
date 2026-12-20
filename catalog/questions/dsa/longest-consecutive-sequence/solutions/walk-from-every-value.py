def longest_consecutive(nums: list[int]) -> int:
    present = set(nums)  # every value, once
    best = 0
    for value in present:
        length = 1
        after = value + 1
        while after in present:
            length += 1
            after += 1
        best = max(best, length)
    return best
