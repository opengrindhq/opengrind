def h_index(citations: list[int]) -> int:
    n = len(citations)
    for i, c in enumerate(citations):
        papers = n - i  # the papers from i to the end; paper i has the fewest citations of them
        if c >= papers:
            return papers
    return 0
