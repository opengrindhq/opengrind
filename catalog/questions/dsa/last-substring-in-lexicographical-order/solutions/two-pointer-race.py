def last_substring(s: str) -> str:
    n = len(s)
    # i is the best start so far, j is the challenger, and k is how many letters from them have matched.
    i, j, k = 0, 1, 0
    while j + k < n:
        a, b = s[i + k], s[j + k]
        if a == b:
            k += 1
            continue
        if a < b:
            # The challenger beats start i and every start up to i + k. Drop them, and never fall behind j.
            i = max(i + k + 1, j)
        else:
            # Start i beats the challenger and every start up to j + k. Drop them.
            j = j + k + 1
        if i == j:
            j += 1
        k = 0
    return s[i:]
