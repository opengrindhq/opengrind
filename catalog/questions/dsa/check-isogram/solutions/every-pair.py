def is_isogram(text: str) -> bool:
    lower = text.lower()
    n = len(lower)
    for i in range(n):
        if not ('a' <= lower[i] <= 'z'):
            continue
        for j in range(i + 1, n):
            if lower[i] == lower[j]:
                return False
    return True
