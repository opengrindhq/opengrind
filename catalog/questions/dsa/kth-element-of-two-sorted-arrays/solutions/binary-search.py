def kth_element(a: list[int], b: list[int], k: int) -> int:
    if len(a) > len(b):
        a, b = b, a
    m, n = len(a), len(b)
    low, high = max(0, k - n), min(k, m)
    while low < high:
        i = (low + high) // 2
        if a[i] < b[k - i - 1]:
            low = i + 1
        else:
            high = i
    i = low
    j = k - i
    best = None
    if i > 0:
        best = a[i - 1]
    if j > 0:
        best = b[j - 1] if best is None else max(best, b[j - 1])
    return best
