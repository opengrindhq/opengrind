def find_longest_uncommon(strs: list[str]) -> int:
    # Wrong on purpose: tests for a contiguous substring instead of a subsequence.
    best = -1
    for i, s in enumerate(strs):
        if not any(j != i and s in t for j, t in enumerate(strs)):
            best = max(best, len(s))
    return best
