def k_similarity(s1: str, s2: str) -> int:
    # Wrong on purpose: at each wrong position, swap in the first later letter that matches it, even if that letter was already right.
    s = list(s1)
    n = len(s)
    k = 0
    for i in range(n):
        if s[i] != s2[i]:
            for j in range(i + 1, n):
                if s[j] == s2[i]:
                    s[i], s[j] = s[j], s[i]
                    k += 1
                    break
    return k
