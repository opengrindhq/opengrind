def can_split(s: str) -> bool:
    n = len(s)
    for i in range(1, n - 1):
        for j in range(i + 1, n):
            a, b, c = s[:i], s[i:j], s[j:]
            if (a in b and a in c) or (b in a and b in c) or (c in a and c in b):
                return True
    return False
