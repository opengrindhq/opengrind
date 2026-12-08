def sum_of_unique(nums: list[int]) -> int:
    # Wrong on purpose: takes a value back out on every repeat, not only the second sighting.
    seen = set()
    total = 0
    for value in nums:
        if value in seen:
            total -= value
        else:
            seen.add(value)
            total += value
    return total
