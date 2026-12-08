def count_valid_pairs(arr, k, x):
    # Wrong on purpose: counts divisible elements by position between i and j, not by value.
    total = 0
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            if arr[i] <= arr[j]:
                inside = sum(1 for t in range(i, j + 1) if arr[t] % x == 0)
                if inside == k:
                    total += 1
    return total
