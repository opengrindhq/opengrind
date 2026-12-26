def smallest_unreachable(arr: list[int]) -> int:
    # Wrong on purpose: returns the smallest positive value that is not in the list.
    present = set(arr)
    k = 1
    while k in present:
        k += 1
    return k
