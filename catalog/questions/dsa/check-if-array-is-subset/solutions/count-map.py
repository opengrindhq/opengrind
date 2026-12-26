def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    counts = {}
    for value in arr1:
        counts[value] = counts.get(value, 0) + 1
    for value in arr2:
        left = counts.get(value, 0)
        if left == 0:
            return False
        counts[value] = left - 1
    return True
