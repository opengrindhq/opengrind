from itertools import combinations


def most_visited_pattern(username, website, timestamp):
    # Wrong on purpose: among tied patterns it keeps the first one found, not the smallest in dictionary order.
    pages_by_user = {}
    for name, page in zip(username, website):
        pages_by_user.setdefault(name, []).append(page)

    users_per_pattern = {}
    for pages in pages_by_user.values():
        for pattern in set(combinations(pages, 3)):
            users_per_pattern[pattern] = users_per_pattern.get(pattern, 0) + 1

    best = max(users_per_pattern.values())
    for pattern, count in users_per_pattern.items():
        if count == best:
            return list(pattern)
