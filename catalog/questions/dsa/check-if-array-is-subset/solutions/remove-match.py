def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    pool = list(arr1)  # the copies nobody has used yet
    for value in arr2:
        if value not in pool:
            return False  # no copy of this value is left
        place = pool.index(value)
        pool.pop(place)  # used: it can't match another value
    return True
