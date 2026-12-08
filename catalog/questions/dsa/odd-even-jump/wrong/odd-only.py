def odd_even_jumps(arr: list[int]) -> int:
    # Wrong on purpose: only odd jumps are ever made, so the even jumps are forgotten.
    n = len(arr)
    next_odd = [-1] * n
    for i in range(n):
        best = -1
        for j in range(i + 1, n):
            if arr[j] >= arr[i] and (best < 0 or arr[j] < arr[best]):
                best = j
        next_odd[i] = best
    can = [False] * n
    can[n - 1] = True
    for i in range(n - 2, -1, -1):
        if next_odd[i] >= 0:
            can[i] = can[next_odd[i]]
    return sum(can)
