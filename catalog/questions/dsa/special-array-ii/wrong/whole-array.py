def is_array_special(nums: list[int], queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: checks the whole array once and gives that answer for every query.
    whole_special = all((nums[i] - nums[i - 1]) % 2 == 1 for i in range(1, len(nums)))
    return [whole_special for _ in queries]
