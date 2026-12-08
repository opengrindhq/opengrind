def longest_bitonic_subsequence(arr):
    n = len(arr)
    best = 0
    for mask in range(1, 1 << n):
        seq = [arr[i] for i in range(n) if mask >> i & 1]
        k = 0
        while k + 1 < len(seq) and seq[k] < seq[k + 1]:
            k += 1
        while k + 1 < len(seq) and seq[k] > seq[k + 1]:
            k += 1
        if k == len(seq) - 1:
            best = max(best, len(seq))
    return best
