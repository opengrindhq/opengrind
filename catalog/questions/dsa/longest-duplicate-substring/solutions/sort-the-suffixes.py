def longest_dup_substring(s):
    n = len(s)
    # Sort the starting positions by the suffix that begins there, using doubling ranks.
    rank = [ord(ch) for ch in s]
    order = list(range(n))
    step = 1
    while True:
        def key(i, rank=rank, step=step):
            return (rank[i], rank[i + step] if i + step < n else -1)
        order.sort(key=key)
        fresh = [0] * n
        fresh[order[0]] = 0
        for idx in range(1, n):
            fresh[order[idx]] = fresh[order[idx - 1]] + (key(order[idx - 1]) < key(order[idx]))
        rank = fresh
        if rank[order[-1]] == n - 1:
            break
        step *= 2

    # Measure how far each neighbouring pair of suffixes shares a front (Kasai's method).
    where = [0] * n
    for idx, start in enumerate(order):
        where[start] = idx
    shared = [0] * n
    h = 0
    for i in range(n):
        if where[i] > 0:
            j = order[where[i] - 1]
            while i + h < n and j + h < n and s[i + h] == s[j + h]:
                h += 1
            shared[where[i]] = h
            if h > 0:
                h -= 1
        else:
            h = 0

    best, at = 0, 0
    for idx in range(1, n):
        if shared[idx] > best:
            best, at = shared[idx], order[idx]
    return s[at:at + best]
