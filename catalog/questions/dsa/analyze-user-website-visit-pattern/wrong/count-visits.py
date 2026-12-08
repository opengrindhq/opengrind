from itertools import combinations


def most_visited_pattern(username, website, timestamp):
    # Wrong on purpose: counts every matching triple, so one user who repeats a pattern adds many times.
    pages_by_user = {}
    for name, page in zip(username, website):
        pages_by_user.setdefault(name, []).append(page)

    counts = {}
    for pages in pages_by_user.values():
        for pattern in combinations(pages, 3):
            counts[pattern] = counts.get(pattern, 0) + 1

    best = max(counts.values())
    return list(min(p for p, count in counts.items() if count == best))
