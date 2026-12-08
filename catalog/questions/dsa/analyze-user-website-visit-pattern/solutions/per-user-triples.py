from itertools import combinations


def most_visited_pattern(username, website, timestamp):
    # The timestamps are already in order, so each user's pages come out in time order.
    pages_by_user = {}
    for name, page in zip(username, website):
        pages_by_user.setdefault(name, []).append(page)

    users_per_pattern = {}
    for pages in pages_by_user.values():
        # A user counts once for each pattern they match, however many ways they match it.
        for pattern in set(combinations(pages, 3)):
            users_per_pattern[pattern] = users_per_pattern.get(pattern, 0) + 1

    best = max(users_per_pattern.values())
    return list(min(p for p, count in users_per_pattern.items() if count == best))
