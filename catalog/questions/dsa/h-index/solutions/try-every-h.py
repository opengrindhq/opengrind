def h_index(citations: list[int]) -> int:
    for h in range(len(citations), -1, -1):
        reached = sum(1 for c in citations if c >= h)  # papers with at least h citations
        if reached >= h:
            return h
    return 0
