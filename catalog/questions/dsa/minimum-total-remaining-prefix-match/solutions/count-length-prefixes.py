def best_prefix(strings: list[str]) -> str:
    n = len(strings)
    counts: dict[str, int] = {}
    for s in strings:
        length = len(s)
        if length >= n:
            prefix = s[:n]
            counts[prefix] = counts.get(prefix, 0) + 1
    if not counts:
        return 'a' * n
    best, most = '', 0
    for candidate, count in counts.items():
        saved = count * n
        if saved > most or (saved == most and candidate < best):
            best, most = candidate, saved
    return best
