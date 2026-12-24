def longest_dup_substring(s):
    n = len(s)
    # Sort the starting positions by the suffix that begins there. Each round ranks twice as many letters.
    rank = [ord(ch) for ch in s]
    order = list(range(n))
    step = 1
    while True:
        front = rank
        back = [rank[i + step] if i + step < n else -1 for i in range(n)]
        order.sort(key=lambda i: (front[i], back[i]))
        fresh = [0] * n
        for idx in range(1, n):
            a, b = order[idx - 1], order[idx]
            fresh[b] = fresh[a] + ((front[a], back[a]) < (front[b], back[b]))
        rank = fresh
        if rank[order[-1]] == n - 1:
            break
        step *= 2

    # Measure how many letters each suffix shares with the one just above it (Kasai's method).
    where = [0] * n
    for idx, start in enumerate(order):
        where[start] = idx
    shared = [0] * n
    h = 0
    for i in range(n):
        place = where[i]
        if place > 0:
            j = order[place - 1]
            while i + h < n and j + h < n and s[i + h] == s[j + h]:
                h += 1
            shared[place] = h
            if h > 0:
                h -= 1
        else:
            h = 0

    best, at = 0, 0
    for idx in range(1, n):
        length = shared[idx]
        if length > best:
            best, at = length, order[idx]
    return s[at:at + best]
