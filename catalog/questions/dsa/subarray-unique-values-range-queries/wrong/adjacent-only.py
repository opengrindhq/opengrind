def all_unique_in_ranges(nums: list[int], queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: only neighbouring positions are compared.
    return [all(nums[i] != nums[i + 1] for i in range(l, r)) for l, r in queries]
