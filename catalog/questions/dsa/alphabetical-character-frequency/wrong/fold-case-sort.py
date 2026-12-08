def char_counts(s: str) -> list[str]:
    # Wrong on purpose: sorts by lowercase form, so Y and y sit together.
    counts: dict[str, int] = {}
    for c in s:
        if c != ' ':
            counts[c] = counts.get(c, 0) + 1
    return [f'{c} {counts[c]}' for c in sorted(counts, key=str.lower)]
