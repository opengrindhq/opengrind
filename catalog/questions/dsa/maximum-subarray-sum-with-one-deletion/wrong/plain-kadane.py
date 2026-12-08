def maximum_sum(arr: list[int]) -> int:
    # Wrong on purpose: no deletion is ever considered, so this is the plain best part.
    current = best = arr[0]
    for x in arr[1:]:
        current = max(current + x, x)
        best = max(best, current)
    return best
