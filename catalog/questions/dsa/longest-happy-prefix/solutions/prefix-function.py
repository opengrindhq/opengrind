def longest_prefix(s: str) -> str:
    n = len(s)
    # best[i] is the length of the longest happy prefix of s[:i + 1].
    best = [0] * n
    k = 0
    for i in range(1, n):
        # Fall back to shorter matches until the next letter extends one, or no match is left.
        while k > 0 and s[i] != s[k]:
            k = best[k - 1]
        if s[i] == s[k]:
            k += 1
        best[i] = k
    return s[:best[-1]]
