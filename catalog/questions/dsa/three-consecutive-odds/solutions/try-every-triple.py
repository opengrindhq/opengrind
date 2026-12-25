def three_consecutive_odds(arr):
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                neighbours = j == i + 1 and k == j + 1
                odds = arr[i] % 2 + arr[j] % 2 + arr[k] % 2
                found = neighbours and odds == 3
                if found:
                    return True
    return False
