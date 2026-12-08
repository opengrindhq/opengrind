def max_palindromes(s, k):
    n = len(s)
    # pal[a][b] is True when s[a..b] reads the same forwards and backwards.
    pal = [[False] * n for _ in range(n)]
    for a in range(n - 1, -1, -1):
        for b in range(a, n):
            if s[a] == s[b] and (b - a < 2 or pal[a + 1][b - 1]):
                pal[a][b] = True

    count = 0
    last = -1  # where the last chosen palindrome ended
    for end in range(n):
        # Take the first palindrome ending here that is long enough and starts after `last`.
        for start in range(last + 1, end - k + 2):
            if pal[start][end]:
                count += 1
                last = end
                break
    return count
