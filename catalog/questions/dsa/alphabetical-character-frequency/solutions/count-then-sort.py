def char_counts(s: str) -> list[str]:
    counts: dict[str, int] = {}
    for c in s:
        if c != ' ':
            counts[c] = counts.get(c, 0) + 1
    order = sorted(counts)  # each different character once, lowest code first
    out = []
    for key in order:
        out.append(f'{key} {counts[key]}')
    return out
