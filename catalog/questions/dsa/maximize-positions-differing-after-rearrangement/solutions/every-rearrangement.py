def max_differing_positions(s: str) -> int:
    n = len(s)
    letters = sorted(s)
    best = 0
    while True:
        t = "".join(letters)
        changed = 0
        for k in range(n):
            if t[k] != s[k]:
                changed += 1
        best = max(best, changed)

        # Step to the next order, the way a dictionary lists them.
        i = n - 2
        while i >= 0 and letters[i] >= letters[i + 1]:
            i -= 1
        if i < 0:
            return best
        j = n - 1
        while letters[j] <= letters[i]:
            j -= 1
        letters[i], letters[j] = letters[j], letters[i]
        letters[i + 1:] = letters[i + 1:][::-1]
