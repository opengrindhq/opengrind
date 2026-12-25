def len_longest_fib_subseq(arr):
    n = len(arr)
    best = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            a, b, last, length = arr[i], arr[j], j, 2
            while True:
                want = a + b
                k = last + 1
                while k < n and arr[k] < want:
                    k += 1
                if k < n and arr[k] == want:
                    length += 1
                    last = k
                    a, b = b, want
                else:
                    break
            if length >= 3:
                best = max(best, length)
    return best
