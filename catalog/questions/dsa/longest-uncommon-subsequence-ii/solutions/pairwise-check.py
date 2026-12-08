def find_longest_uncommon(strs: list[str]) -> int:
    def is_subsequence(s: str, t: str) -> bool:
        i = 0
        for c in t:
            if i < len(s) and s[i] == c:
                i += 1
        return i == len(s)

    best = -1
    for i, s in enumerate(strs):
        # An identical copy at another position also contains s, so duplicates are ruled out here.
        if not any(j != i and is_subsequence(s, t) for j, t in enumerate(strs)):
            best = max(best, len(s))
    return best
