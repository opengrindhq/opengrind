def maximum_length(s):
    # For each letter, the three longest blocks seen so far, longest first.
    tops = [[0, 0, 0] for _ in range(26)]
    i = 0
    n = len(s)
    while i < n:
        j = i
        while j < n and s[j] == s[i]:
            j += 1
        top = tops[ord(s[i]) - ord("a")]
        top.append(j - i)
        top.sort(reverse=True)
        del top[3:]
        i = j
    best = -1
    for a, b, c in tops:
        for k in (a - 2, min(a - 1, b), c):
            if k >= 1:
                best = max(best, k)
    return best
