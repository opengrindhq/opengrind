def frequency_sort(nums: list[int]) -> list[int]:
    # Wrong on purpose: sorts by count only, so equal counts keep their input order.
    count = {}
    for v in nums:
        count[v] = count.get(v, 0) + 1
    return sorted(nums, key=lambda v: count[v])
