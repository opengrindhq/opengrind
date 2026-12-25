def dominant_index(nums: list[int]) -> int:
    ordered = sorted(nums)
    largest = ordered[-1]
    second = ordered[-2]
    needed = 2 * second
    if largest < needed:
        return -1
    return nums.index(largest)
