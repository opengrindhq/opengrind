def divide_array(nums: list[int], k: int) -> list[list[int]]:
    values = sorted(nums)
    groups = []
    for i in range(0, len(values), 3):
        group = values[i:i + 3]
        # The smallest value left goes with the two next smallest: if any split works, this one does.
        span = group[2] - group[0]
        if span > k:
            return []
        groups.append(group)
    return groups
