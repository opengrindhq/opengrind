def most_visited_pattern(username, website, timestamp):
    # The timestamps are already in order, so each user's pages come out in time order.
    pages_by_user = {}
    for name, page in zip(username, website):
        pages_by_user.setdefault(name, []).append(page)

    users_per_pattern = {}
    for name, pages in pages_by_user.items():
        # A set, so a user counts once for a pattern, however many ways they match it.
        patterns = set()
        m = len(pages)
        for a in range(m - 2):
            for b in range(a + 1, m - 1):
                for c in range(b + 1, m):
                    pick = (pages[a], pages[b], pages[c])
                    patterns.add(pick)
        for pattern in patterns:
            users_per_pattern[pattern] = users_per_pattern.get(pattern, 0) + 1

    best = max(users_per_pattern.values())
    chosen = None
    for pattern, count in users_per_pattern.items():
        # Tuples compare page by page, which is dictionary order.
        if count == best and (chosen is None or pattern < chosen):
            chosen = pattern
    return list(chosen)
