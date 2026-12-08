def longest_bitonic_subsequence(arr):
    # Wrong on purpose: only the rising side is measured.
    n = len(arr)
    rise = [1] * n
    for i in range(n):
        for j in range(i):
            if arr[j] < arr[i]:
                rise[i] = max(rise[i], rise[j] + 1)
    return max(rise)
