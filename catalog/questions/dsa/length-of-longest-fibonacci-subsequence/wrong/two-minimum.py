def len_longest_fib_subseq(arr):
    # Wrong on purpose: any pair counts as a chain of two, even when no chain of three exists.
    n = len(arr)
    position = {value: index for index, value in enumerate(arr)}
    length = [[2] * n for _ in range(n)]
    best = 0
    for j in range(n):
        for i in range(j):
            k = position.get(arr[j] - arr[i])
            if k is not None and k < i:
                length[i][j] = length[k][i] + 1
                best = max(best, length[i][j])
    return max(best, 2) if n >= 2 else 0
