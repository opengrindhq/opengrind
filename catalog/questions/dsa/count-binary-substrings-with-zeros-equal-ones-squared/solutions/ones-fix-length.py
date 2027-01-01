def count_zero_square_substrings(s: str) -> int:
    n = len(s)
    prefix = [0] * (n + 1)
    seen = 0
    for i, ch in enumerate(s):
        if ch == '1':
            seen += 1
        prefix[i + 1] = seen
    total = 0
    for k in range(1, n + 1):
        if k + k * k > n:
            break
        zeros = k * k
        length = k + zeros
        for start in range(n - length + 1):
            end = start + length
            ones = prefix[end] - prefix[start]
            if ones == k:
                total += 1
    return total
