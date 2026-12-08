def divide_array(nums: list[int], k: int) -> list[list[int]]:
    values = sorted(nums)
    groups = []
    for i in range(0, len(values), 3):
        group = values[i:i + 3]
        # Sorted, the group holding the smallest value is the three smallest; if any split works, this one does.
        if group[2] - group[0] > k:
            return []
        groups.append(group)
    return groups
