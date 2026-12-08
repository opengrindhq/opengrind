def distinct_difference_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: the suffix's distinct count is taken as the whole list's distinct count minus the prefix's.
    total = len(set(nums))
    seen = set()
    diff = []
    for x in nums:
        seen.add(x)
        diff.append(len(seen) - (total - len(seen)))
    return diff
