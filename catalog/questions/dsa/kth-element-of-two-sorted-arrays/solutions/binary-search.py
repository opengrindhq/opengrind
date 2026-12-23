def kth_element(a: list[int], b: list[int], k: int) -> int:
    if len(a) > len(b):
        a, b = b, a
    m, n = len(a), len(b)
    # a gives at least what b can't, and at most all it has or all k.
    low, high = max(0, k - n), min(k, m)
    while low < high:
        i = (low + high) // 2
        j = k - i
        next_a = a[i]
        last_b = b[j - 1]
        if next_a < last_b:
            low = i + 1  # a smaller value was left behind in a: i is too few
        else:
            high = i  # i is enough, so more is never needed
    i = low
    j = k - i
    last_a = a[i - 1] if i > 0 else -1  # below every value: nothing taken here
    last_b = b[j - 1] if j > 0 else -1
    best = max(last_a, last_b)
    return best
