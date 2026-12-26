def is_sortable(s: str) -> bool:
    n = len(s)
    for p in range(n + 1):
        removed = [i for i in range(n) if (i < p and s[i] == '0') or (i >= p and s[i] == '1')]
        works = all(removed[k + 1] - removed[k] > 1 for k in range(len(removed) - 1))
        if works:
            return True
    return False
