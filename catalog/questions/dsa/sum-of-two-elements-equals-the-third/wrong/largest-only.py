def has_triplet(arr: list[int]) -> bool:
    # Wrong on purpose: assumes the sum is always the largest value in the list.
    target = max(arr)
    seen = set()
    for x in arr:
        need = target - x
        if need in seen:
            return True
        seen.add(x)
    return False
