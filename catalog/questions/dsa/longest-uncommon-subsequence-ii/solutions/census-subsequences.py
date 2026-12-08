def find_longest_uncommon(strs: list[str]) -> int:
    # Count, for every distinct subsequence, how many entries contain it.
    owners: dict[str, int] = {}
    for s in strs:
        found = set()
        for mask in range(1 << len(s)):
            found.add("".join(s[i] for i in range(len(s)) if mask >> i & 1))
        for t in found:
            owners[t] = owners.get(t, 0) + 1
    best = -1
    for t, count in owners.items():
        if count == 1:
            best = max(best, len(t))
    return best
