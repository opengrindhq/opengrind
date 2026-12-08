def are_almost_equal(s1: str, s2: str) -> bool:
    if s1 == s2:
        return True
    n = len(s1)
    for i in range(n):
        for j in range(i + 1, n):
            letters = list(s1)
            letters[i], letters[j] = letters[j], letters[i]
            if "".join(letters) == s2:
                return True
    return False
