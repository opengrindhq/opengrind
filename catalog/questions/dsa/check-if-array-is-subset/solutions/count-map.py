def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    counts = {}
    for x in arr1:
        counts[x] = counts.get(x, 0) + 1
    for x in arr2:
        left = counts.get(x, 0)
        if left == 0:
            return False
        counts[x] = left - 1
    return True
