def is_possible_to_split(nums: list[int]) -> bool:
    counts = {}
    for value in nums:
        counts[value] = counts.get(value, 0) + 1
        if counts[value] > 2:
            return False
    return True
