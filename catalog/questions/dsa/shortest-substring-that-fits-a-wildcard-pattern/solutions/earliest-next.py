NONE = float("inf")


def shortest_matching_substring(s, p):
    first, middle, last = p.split("*")
    n = len(s)
    firsts = occurrences(s, first)
    middles = occurrences(s, middle)
    lasts = occurrences(s, last)

    # next_middle[q] is the earliest copy of middle that begins at q or later.
    # next_last is the same for last.
    next_middle = [NONE] * (n + 2)
    next_last = [NONE] * (n + 2)
    for q in range(n, -1, -1):
        next_middle[q] = q if middles[q] else next_middle[q + 1]
        next_last[q] = q if lasts[q] else next_last[q + 1]

    best = NONE
    for i in range(n + 1):
        if not firsts[i]:
            continue
        after_first = i + len(first)
        j = next_middle[after_first]
        if j == NONE:
            continue
        after_middle = j + len(middle)
        k = next_last[after_middle]
        if k == NONE:
            continue
        length = k + len(last) - i
        best = min(best, length)
    return best if best < NONE else -1


def occurrences(text, piece):
    """hits[q] is True when a copy of piece begins at place q of text."""
    n, m = len(text), len(piece)
    if m == 0:
        # An empty piece fits at every place, the end of the text included.
        return [True] * (n + 1) + [False]

    # fail[t]: how many of the last letters of piece[:t + 1] also begin the piece, but not all t + 1.
    fail = [0] * m
    front = 0
    for t in range(1, m):
        while front and piece[t] != piece[front]:
            front = fail[front - 1]
        if piece[t] == piece[front]:
            front += 1
        fail[t] = front

    hits = [False] * (n + 2)
    kept = 0
    for place in range(n):
        matched = before = kept
        while matched and text[place] != piece[matched]:
            matched = fail[matched - 1]
        if text[place] == piece[matched]:
            matched += 1
        # The next copy may begin inside a full one, so keep the letters that can belong to both.
        kept = fail[m - 1] if matched == m else matched
        start = place - matched + 1
        if matched == m:
            hits[start] = True
    return hits
