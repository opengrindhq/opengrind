def h_index(citations: list[int]) -> int:
    for h in range(len(citations), -1, -1):
        if sum(1 for c in citations if c >= h) >= h:
            return h
    return 0
