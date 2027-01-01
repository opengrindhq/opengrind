def maximum_removals(s: str, p: str, removable: list[int]) -> int:
    # Wrong on purpose: it pins p to its first match in s and stops when one of those letters is deleted.
    used = set()
    j = 0
    for idx, ch in enumerate(s):
        if j < len(p) and ch == p[j]:
            used.add(idx)
            j += 1
    for k, idx in enumerate(removable):
        if idx in used:
            return k
    return len(removable)
