from itertools import combinations


def most_visited_pattern(username, website, timestamp):
    # Wrong on purpose: only counts three pages visited back to back.
    pages_by_user = {}
    for name, page in zip(username, website):
        pages_by_user.setdefault(name, []).append(page)

    counts = {}
    for pages in pages_by_user.values():
        for i in range(len(pages) - 2):
            pattern = tuple(pages[i:i + 3])
            counts[pattern] = counts.get(pattern, 0) + 1
    if not counts:
        return []
    best = max(counts.values())
    return list(min(p for p, count in counts.items() if count == best))
