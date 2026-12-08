def smallest_string(s: str) -> str:
    best = None
    n = len(s)
    for i in range(n):
        for j in range(i, n):
            shifted = "".join("z" if c == "a" else chr(ord(c) - 1) for c in s[i:j + 1])
            candidate = s[:i] + shifted + s[j + 1:]
            if best is None or candidate < best:
                best = candidate
    return best
