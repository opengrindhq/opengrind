def min_rotations(s: str) -> int:
    n = len(s)
    for k in range(1, n + 1):
        if all(s[(i + k) % n] == s[i] for i in range(n)):
            return k
    return n
