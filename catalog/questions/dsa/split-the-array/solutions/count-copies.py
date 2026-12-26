def is_possible_to_split(nums: list[int]) -> bool:
    counts = {}
    for value in nums:
        copies = counts.get(value, 0) + 1
        counts[value] = copies
        if copies > 2:
            return False
    return True
