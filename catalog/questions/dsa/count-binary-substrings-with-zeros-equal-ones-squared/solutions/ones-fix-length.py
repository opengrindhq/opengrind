def count_zero_square_substrings(s: str) -> int:
    n = len(s)
    prefix = [0] * (n + 1)
    for i, ch in enumerate(s):
        prefix[i + 1] = prefix[i] + (ch == '1')
    total = 0
    k = 1
    while k * (k + 1) <= n:
        length = k * (k + 1)
        for start in range(n - length + 1):
            if prefix[start + length] - prefix[start] == k:
                total += 1
        k += 1
    return total
