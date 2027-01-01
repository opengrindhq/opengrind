def rearrange_alternating(arr: list[int]) -> list[int]:
    n = len(arr)
    for place in range(n):
        want_nonneg = place % 2 == 0
        found = None
        for j in range(place, n):
            if (arr[j] >= 0) == want_nonneg:
                found = j
                break
        if found is None:
            break
        arr[place], arr[found] = arr[found], arr[place]
    return arr
