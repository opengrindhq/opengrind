def smallest_unreachable(arr: list[int]) -> int:
    # Wrong on purpose: returns the smallest positive value missing from the list itself.
    present = set(arr)
    k = 1
    while k in present:
        k += 1
    return k
