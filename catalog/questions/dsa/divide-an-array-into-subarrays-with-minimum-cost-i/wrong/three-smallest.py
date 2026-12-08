def minimum_cost(nums: list[int]) -> int:
    # Wrong on purpose: adds the three smallest values, ignoring that the first piece must start at the first element.
    return sum(sorted(nums)[:3])
