def divide_array(nums: list[int], k: int) -> list[list[int]]:
    # Wrong on purpose: the triples are cut in the order the values were given, without sorting.
    groups = []
    for i in range(0, len(nums), 3):
        group = nums[i:i + 3]
        if max(group) - min(group) > k:
            return []
        groups.append(group)
    return groups
