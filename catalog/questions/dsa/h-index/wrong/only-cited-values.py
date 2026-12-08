def h_index(citations: list[int]) -> int:
    # Wrong on purpose: only tries counts that some paper actually has.
    best = 0
    for h in set(citations):
        if sum(1 for c in citations if c >= h) >= h:
            best = max(best, h)
    return best
