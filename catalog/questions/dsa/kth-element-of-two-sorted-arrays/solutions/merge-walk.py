def kth_element(a: list[int], b: list[int], k: int) -> int:
    i = j = 0
    last = None
    for _ in range(k):
        if j >= len(b) or (i < len(a) and a[i] <= b[j]):
            last = a[i]
            i += 1
        else:
            last = b[j]
            j += 1
    return last
