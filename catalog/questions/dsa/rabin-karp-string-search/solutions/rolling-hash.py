def find_occurrences(text, pattern):
    n, m = len(text), len(pattern)
    if m > n:
        return []
    base, mod = 256, 1_000_000_007
    top = pow(base, m - 1, mod)
    target = 0
    for letter in pattern:
        code = ord(letter)
        target = (target * base + code) % mod
    window = 0
    for k in range(m):
        window = (window * base + ord(text[k])) % mod
    found = []
    for i in range(n - m + 1):
        if window == target and text.startswith(pattern, i):
            found.append(i)
        if i + m < n:
            leaving = ord(text[i]) * top % mod
            kept = (window - leaving) % mod
            arriving = ord(text[i + m])
            window = (kept * base + arriving) % mod
    return found
