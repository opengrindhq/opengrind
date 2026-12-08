def duplicate_characters(s: str) -> list[str]:
    # Wrong on purpose: reports every character, including the ones that appear once.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    return [f"{ch} {n}" for ch, n in counts.items()]
