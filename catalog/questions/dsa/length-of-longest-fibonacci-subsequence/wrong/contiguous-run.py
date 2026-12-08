def len_longest_fib_subseq(arr):
    # Wrong on purpose: the chain must be a run of neighbouring values.
    n = len(arr)
    best = 0
    for i in range(n - 2):
        a, b, length = arr[i], arr[i + 1], 2
        for k in range(i + 2, n):
            if arr[k] == a + b:
                length += 1
                a, b = b, arr[k]
            else:
                break
        if length >= 3:
            best = max(best, length)
    return best
