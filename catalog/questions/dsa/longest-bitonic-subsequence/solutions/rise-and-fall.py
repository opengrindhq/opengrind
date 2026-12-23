def longest_bitonic_subsequence(arr):
    n = len(arr)
    rise = [1] * n  # longest strictly rising run ending at each element
    for end in range(n):
        for j in range(end):
            if arr[j] < arr[end]:
                rise[end] = max(rise[end], rise[j] + 1)
    fall = [1] * n  # longest strictly falling run starting at each element
    for start in range(n - 1, -1, -1):
        for j in range(start + 1, n):
            if arr[j] < arr[start]:
                fall[start] = max(fall[start], fall[j] + 1)
    best = 0
    for top in range(n):
        length = rise[top] + fall[top] - 1  # the top is counted in both runs
        best = max(best, length)
    return best
