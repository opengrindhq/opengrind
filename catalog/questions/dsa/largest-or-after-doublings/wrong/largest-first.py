def maximum_or(nums: list[int], k: int) -> int:
    # Wrong on purpose: the largest element takes every doubling, whatever the rest of the list holds.
    values = list(nums)
    biggest = max(range(len(values)), key=lambda i: values[i])
    values[biggest] <<= k
    result = 0
    for value in values:
        result |= value
    return result
