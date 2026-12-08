def max_valid_pairs(arr1: list[int], arr2: list[int], d: int) -> int:
    a = sorted(arr1)
    b = sorted(arr2)
    i = 0
    count = 0
    for y in b:
        # Values of arr1 below this window can't reach this or any later arr2 value.
        while i < len(a) and a[i] < y - d:
            i += 1
        if i < len(a) and a[i] <= y:
            count += 1
            i += 1
    return count
