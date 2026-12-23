def longest_bitonic_subsequence(arr):
    # Wrong on purpose: equal neighbours are allowed in both runs.
    n = len(arr)
    rise = [1] * n
    for end in range(n):
        for j in range(end):
            if arr[j] <= arr[end]:
                rise[end] = max(rise[end], rise[j] + 1)
    fall = [1] * n
    for start in range(n - 1, -1, -1):
        for j in range(start + 1, n):
            if arr[j] <= arr[start]:
                fall[start] = max(fall[start], fall[j] + 1)
    return max(rise[top] + fall[top] - 1 for top in range(n))
