def last_substring(s: str) -> str:
    n = len(s)
    # i is the best start so far, j is the challenger, and k is how many letters from them have matched.
    i, j, k = 0, 1, 0
    while j + k < n:
        p, q = i + k, j + k
        if s[p] == s[q]:
            k += 1
            continue
        if s[p] < s[q]:
            # Starts i to p are beaten. Land past them, and never on a start before j: those are out already.
            i = max(p + 1, j)
        else:
            # Starts j to q are beaten.
            j = q + 1
        if i == j:
            j += 1
        k = 0
    return s[i:]
