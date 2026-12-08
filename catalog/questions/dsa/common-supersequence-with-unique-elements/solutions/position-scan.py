def has_common_supersequence(arr1: list[int], arr2: list[int]) -> bool:
    pos2 = {v: i for i, v in enumerate(arr2)}
    last = -1
    for v in arr1:
        p = pos2.get(v)
        if p is None:
            continue
        if p < last:
            return False
        last = p
    return True
