def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    pool = list(arr1)
    for x in arr2:
        if x not in pool:
            return False
        pool.remove(x)
    return True
