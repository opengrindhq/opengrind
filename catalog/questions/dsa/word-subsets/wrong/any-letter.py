def word_subsets(words1: list[str], words2: list[str]) -> list[str]:
    # Wrong on purpose: only checks that each needed letter appears at all, not how many times.
    needed = set()
    for b in words2:
        needed |= set(b)
    out = []
    for a in words1:
        if all(ch in a for ch in needed):
            out.append(a)
    return out
