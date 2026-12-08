def longest_bitonic_subsequence(arr):
    # Wrong on purpose: equal neighbours are allowed in both runs.
    n = len(arr)
    rise = [1] * n
    for i in range(n):
        for j in range(i):
            if arr[j] <= arr[i]:
                rise[i] = max(rise[i], rise[j] + 1)
    fall = [1] * n
    for i in range(n - 1, -1, -1):
        for j in range(i + 1, n):
            if arr[j] <= arr[i]:
                fall[i] = max(fall[i], fall[j] + 1)
    return max(rise[i] + fall[i] - 1 for i in range(n))
