def all_unique_in_ranges(nums: list[int], queries: list[list[int]]) -> list[bool]:
    return [len(set(nums[l:r + 1])) == r - l + 1 for l, r in queries]
