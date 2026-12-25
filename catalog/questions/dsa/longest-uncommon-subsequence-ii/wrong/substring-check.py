def find_longest_uncommon(strs: list[str]) -> int:
    # Wrong on purpose: looks for the entry in one piece, but letters may be skipped.
    best = -1
    for i, s in enumerate(strs):
        if not any(j != i and s in t for j, t in enumerate(strs)):
            best = max(best, len(s))
    return best
