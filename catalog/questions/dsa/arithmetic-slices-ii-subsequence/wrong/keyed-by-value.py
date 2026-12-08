def number_of_arithmetic_slices(nums: list[int]) -> int:
    # Wrong on purpose: the table is keyed by value, so copies of one value share a single entry.
    ways: dict[int, dict[int, int]] = {}
    total = 0
    for i, x in enumerate(nums):
        gained: dict[int, int] = {}
        for j in range(i):
            d = x - nums[j]
            extend = ways.get(nums[j], {}).get(d, 0)
            total += extend
            gained[d] = gained.get(d, 0) + extend + 1
        table = ways.setdefault(x, {})
        for d, g in gained.items():
            table[d] = table.get(d, 0) + g
    return total
