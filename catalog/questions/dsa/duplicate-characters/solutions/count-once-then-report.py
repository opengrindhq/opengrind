def duplicate_characters(s: str) -> list[str]:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    # A dict keeps its keys in the order they were added: the order of first appearance.
    result = []
    for ch, n in counts.items():
        if n > 1:
            result.append(f"{ch} {n}")
    return result
