def three_consecutive_odds(arr):
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if j == i + 1 and k == j + 1 and arr[i] % 2 and arr[j] % 2 and arr[k] % 2:
                    return True
    return False
