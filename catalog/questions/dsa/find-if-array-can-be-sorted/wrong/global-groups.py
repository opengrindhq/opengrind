def can_sort_array(nums: list[int]) -> bool:
    # Wrong on purpose: gathers equal counts of set bits from the whole array and sorts them, ignoring the numbers between them.
    groups: dict[int, list[int]] = {}
    for i, x in enumerate(nums):
        groups.setdefault(bin(x).count("1"), []).append(i)
    result = list(nums)
    for positions in groups.values():
        values = sorted(nums[i] for i in positions)
        for i, v in zip(positions, values):
            result[i] = v
    return all(result[i] <= result[i + 1] for i in range(len(result) - 1))
