def longest_bitonic_subsequence(arr):
    n = len(arr)
    rise = [1] * n  # longest strictly rising run ending at i
    for i in range(n):
        for j in range(i):
            if arr[j] < arr[i]:
                rise[i] = max(rise[i], rise[j] + 1)
    fall = [1] * n  # longest strictly falling run starting at i
    for i in range(n - 1, -1, -1):
        for j in range(i + 1, n):
            if arr[j] < arr[i]:
                fall[i] = max(fall[i], fall[j] + 1)
    # The element at i is the top, so it is counted in both runs.
    return max(rise[i] + fall[i] - 1 for i in range(n))
