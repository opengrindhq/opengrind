def count_good_triplets(arr, a, b, c):
    # Wrong on purpose: never checks the gap between the first and the last value.
    n = len(arr)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if abs(arr[i] - arr[j]) <= a and abs(arr[j] - arr[k]) <= b:
                    count += 1
    return count
