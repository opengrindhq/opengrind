def linear_search(nums: list[int], target: int) -> int:
    # Wrong on purpose: keeps the last match instead of the first.
    found = -1
    for i, value in enumerate(nums):
        if value == target:
            found = i
    return found
