def is_parent(shorter: str, longer: str) -> bool:
    if len(shorter) != len(longer) - 1:
        return False
    return any(longer[:i] + longer[i + 1:] == shorter for i in range(len(longer)))


def longest_str_chain(words: list[str]) -> int:
    ordered = sorted(dict.fromkeys(words), key=len)  # each different word once, shortest first
    best = {}
    for word in ordered:
        parents = [p for p, other in enumerate(ordered) if is_parent(other, word)]
        best[word] = 1 + max((best[ordered[p]] for p in parents), default=0)
    return max(best.values())
