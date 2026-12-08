def are_occurrences_equal(s: str) -> bool:
    # Wrong on purpose: wrongly requires at least two distinct characters.
    distinct = set(s)
    if len(distinct) < 2:
        return False
    counts = [s.count(c) for c in distinct]
    return all(c == counts[0] for c in counts)
