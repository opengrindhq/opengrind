def kth_element(a: list[int], b: list[int], k: int) -> int:
    i = j = 0
    last = -1
    for taken in range(1, k + 1):
        # Take from a when b is used up, or when a's front is no bigger.
        if j >= len(b) or (i < len(a) and a[i] <= b[j]):
            last = a[i]
            i += 1
        else:
            last = b[j]
            j += 1
    return last
