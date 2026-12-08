INF = 1 << 60


def shortest_matching_substring(s, p):
    first, middle, last = p.split("*")
    n = len(s)
    starts = occurrences(s, first)
    next_middle = next_table(occurrences(s, middle), n)
    next_last = next_table(occurrences(s, last), n)

    best = INF
    for i in range(n + 1):
        if not starts[i]:
            continue
        j = next_middle[i + len(first)]
        if j == INF:
            continue
        k = next_last[j + len(middle)]
        if k == INF:
            continue
        best = min(best, k + len(last) - i)
    return best if best < INF else -1


def occurrences(text, pattern):
    """hits[q] is True when pattern starts at position q of text."""
    n, m = len(text), len(pattern)
    hits = [False] * (n + 2)
    if m == 0:
        for q in range(n + 1):
            hits[q] = True
        return hits

    # Prefix function of the pattern, then one pass over the text.
    fail = [0] * m
    k = 0
    for q in range(1, m):
        while k and pattern[q] != pattern[k]:
            k = fail[k - 1]
        if pattern[q] == pattern[k]:
            k += 1
        fail[q] = k

    k = 0
    for q, ch in enumerate(text):
        while k and ch != pattern[k]:
            k = fail[k - 1]
        if ch == pattern[k]:
            k += 1
        if k == m:
            hits[q - m + 1] = True
            k = fail[k - 1]
    return hits


def next_table(hits, n):
    """nxt[q] is the first start at or after q, or INF when there is none."""
    nxt = [INF] * (n + 2)
    for q in range(n, -1, -1):
        nxt[q] = q if hits[q] else nxt[q + 1]
    return nxt
