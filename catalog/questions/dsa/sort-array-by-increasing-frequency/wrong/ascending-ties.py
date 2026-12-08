def frequency_sort(nums: list[int]) -> list[int]:
    # Wrong on purpose: on equal counts the smaller value comes first.
    count = {}
    for v in nums:
        count[v] = count.get(v, 0) + 1
    return sorted(nums, key=lambda v: (count[v], v))
