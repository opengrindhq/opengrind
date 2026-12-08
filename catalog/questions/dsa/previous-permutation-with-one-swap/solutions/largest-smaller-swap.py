def prev_perm_opt1(arr: list[int]) -> list[int]:
    n = len(arr)
    # The last drop: everything after this place is in order.
    i = n - 2
    while i >= 0 and arr[i] <= arr[i + 1]:
        i -= 1
    if i < 0:
        return list(arr)
    # Values after i are in order, so the largest value below arr[i] is the rightmost one below it.
    j = n - 1
    while arr[j] >= arr[i]:
        j -= 1
    # Take the leftmost copy of that value: it keeps the bigger number further forward.
    while j - 1 > i and arr[j - 1] == arr[j]:
        j -= 1
    result = list(arr)
    result[i], result[j] = result[j], result[i]
    return result
