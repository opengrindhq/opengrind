def len_longest_fib_subseq(arr):
    n = len(arr)
    position = {value: index for index, value in enumerate(arr)}
    # length[i][j]: the longest Fibonacci-like chain that ends with arr[i], arr[j], for i < j.
    length = [[2] * n for _ in range(n)]
    best = 0
    for j in range(n):
        for i in range(j):
            k = position.get(arr[j] - arr[i])
            if k is not None and k < i:
                length[i][j] = length[k][i] + 1
                best = max(best, length[i][j])
    return best if best >= 3 else 0
