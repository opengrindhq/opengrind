def predecessor_sum(nums: list[int]) -> int:
    ordered = sorted(nums)
    first = ordered.index(nums[-1])
    return sum(ordered[:first])
