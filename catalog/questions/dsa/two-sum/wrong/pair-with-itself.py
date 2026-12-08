def two_sum(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: looks the partner up in a table of every position, so a value can pair with itself.
    index = {value: i for i, value in enumerate(nums)}
    for i, value in enumerate(nums):
        j = index.get(target - value)
        if j is not None:
            return [i, j]
    return []
