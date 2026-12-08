def contains_pattern(arr, m, k):
    # Wrong on purpose: counts every match m places apart, even when they are not back to back.
    matches = 0
    for i in range(len(arr) - m):
        if arr[i] == arr[i + m]:
            matches += 1
    return matches >= m * (k - 1)
