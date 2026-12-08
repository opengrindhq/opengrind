def are_occurrences_equal(s: str) -> bool:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    target = next(iter(counts.values()))
    return all(c == target for c in counts.values())
