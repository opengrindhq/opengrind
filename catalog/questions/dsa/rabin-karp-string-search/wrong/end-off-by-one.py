def find_occurrences(text, pattern):
    # Wrong on purpose: the window loop stops one position early.
    n, m = len(text), len(pattern)
    if m > n:
        return []
    base, mod = 256, 1_000_000_007
    top = pow(base, m - 1, mod)
    target = 0
    window = 0
    for ch in pattern:
        target = (target * base + ord(ch)) % mod
    for ch in text[:m]:
        window = (window * base + ord(ch)) % mod
    found = []
    for i in range(n - m):
        if window == target and text[i:i + m] == pattern:
            found.append(i)
        if i + m < n:
            window = ((window - ord(text[i]) * top) * base + ord(text[i + m])) % mod
    return found
