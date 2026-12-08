def divide_array(nums: list[int], k: int) -> list[list[int]]:
    # Wrong on purpose: only the gaps between neighbouring values are checked, not the span of the triple.
    values = sorted(nums)
    groups = []
    for i in range(0, len(values), 3):
        group = values[i:i + 3]
        if group[1] - group[0] > k or group[2] - group[1] > k:
            return []
        groups.append(group)
    return groups
