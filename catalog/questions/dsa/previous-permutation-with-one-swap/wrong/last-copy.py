def prev_perm_opt1(arr: list[int]) -> list[int]:
    # Wrong on purpose: swap the drop with the rightmost value below it, not the leftmost copy of that value.
    n = len(arr)
    i = n - 2
    while i >= 0 and arr[i] <= arr[i + 1]:
        i -= 1
    if i < 0:
        return list(arr)
    j = n - 1
    while arr[j] >= arr[i]:
        j -= 1
    result = list(arr)
    result[i], result[j] = result[j], result[i]
    return result
