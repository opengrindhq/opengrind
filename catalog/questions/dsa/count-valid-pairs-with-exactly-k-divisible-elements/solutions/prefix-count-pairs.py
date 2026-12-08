def count_valid_pairs(arr: list[int], k: int, x: int) -> int:
    top = max(arr)
    pref = [0] * (top + 1)
    for v in arr:
        if v % x == 0:
            pref[v] += 1
    for v in range(1, top + 1):
        pref[v] += pref[v - 1]
    total = 0
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            if arr[i] <= arr[j] and pref[arr[j]] - pref[arr[i] - 1] == k:
                total += 1
    return total
