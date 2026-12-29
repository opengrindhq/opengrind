def substring_in_rotation(s: str, t: str) -> bool:
    n, m = len(s), len(t)
    for start in range(n):
        # The rotation that begins at letter `start` of s.
        front = s[:start]
        rest = s[start:]
        rotation = rest + front
        window = rotation[:m]
        if window == t:
            return True
    return False
