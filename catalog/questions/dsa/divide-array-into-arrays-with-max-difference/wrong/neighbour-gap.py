def divide_array(nums: list[int], k: int) -> list[list[int]]:
    # Wrong on purpose: only the gaps between neighbouring values are checked, not the span of the whole group.
    values = sorted(nums)
    groups = []
    for i in range(0, len(values), 3):
        group = values[i:i + 3]
        for j in range(1, 3):
            gap = group[j] - group[j - 1]
            if gap > k:
                return []
        span = group[2] - group[0]  # measured but never compared with k: the mistake
        groups.append(group)
    return groups
