def min_swaps(a: list[int], b: list[int]) -> int:
    now = b[:]
    swaps = 0
    for i in range(len(a)):
        if now[i] != a[i]:
            j = now.index(a[i], i)
            now[i], now[j] = now[j], now[i]
            swaps += 1
    return swaps
