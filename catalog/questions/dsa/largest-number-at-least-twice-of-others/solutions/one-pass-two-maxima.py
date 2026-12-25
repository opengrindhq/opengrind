def dominant_index(nums: list[int]) -> int:
    largest_index = 0
    largest = second = -1
    for i, value in enumerate(nums):
        if value > largest:
            second = largest
            largest = value
            largest_index = i
        elif value > second:
            second = value
    needed = 2 * second
    return largest_index if largest >= needed else -1
