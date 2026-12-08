def min_rotations(s: str) -> int:
    # Wrong on purpose: returns the shortest block without checking that it divides the length.
    n = len(s)
    pi = [0] * n
    for i in range(1, n):
        k = pi[i - 1]
        while k and s[i] != s[k]:
            k = pi[k - 1]
        if s[i] == s[k]:
            k += 1
        pi[i] = k
    return n - pi[-1]
