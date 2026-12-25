def duplicate_characters(s: str) -> list[str]:
    # Wrong on purpose: returns the answer in alphabetical order instead of the order of first appearance.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    return sorted(f"{ch} {n}" for ch, n in counts.items() if n > 1)
