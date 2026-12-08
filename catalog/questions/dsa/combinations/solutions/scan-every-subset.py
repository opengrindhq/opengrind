def combine(n, k):
    result = []
    for mask in range(1 << n):
        if bin(mask).count("1") == k:
            result.append([i + 1 for i in range(n) if mask >> i & 1])
    return result
