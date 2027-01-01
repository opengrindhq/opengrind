def count_valid_pairs(arr: list[int], k: int, x: int) -> int:
    top = max(arr)
    pref = [0] * (top + 1)
    for v in arr:
        if v % x == 0:
            pref[v] += 1
    for value in range(1, top + 1):
        pref[value] += pref[value - 1]
    total = 0
    n = len(arr)
    for i in range(n - 1):
        for j in range(i + 1, n):
            lo, hi = arr[i], arr[j]
            if lo <= hi:
                up_to_hi = pref[hi]
                below_lo = pref[lo - 1]
                inside = up_to_hi - below_lo
                if inside == k:
                    total += 1
    return total
