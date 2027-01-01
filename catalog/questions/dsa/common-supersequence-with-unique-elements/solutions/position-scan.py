def has_common_supersequence(arr1: list[int], arr2: list[int]) -> bool:
    pos = {v: i for i, v in enumerate(arr2)}
    last = -1
    for v in arr1:
        p = pos.get(v, -1)
        if p < 0:
            continue  # not in arr2, so it can't clash
        # Every shared number so far sits at last or before it.
        if p < last:
            return False
        last = p
    return True
