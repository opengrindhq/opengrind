def frequency_sort(nums: list[int]) -> list[int]:
    count = {}
    for v in nums:
        count[v] = count.get(v, 0) + 1
    # Rarer values first; on equal counts the negated value puts the larger one first.
    return sorted(nums, key=lambda v: (count[v], -v))
