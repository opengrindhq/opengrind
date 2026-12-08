def min_cost_split(s: str, words: list[str], costs: list[int]) -> list[int]:
    # Wrong on purpose: from each position take the cheapest word that starts there.
    pos = 0
    total = 0
    n = len(s)
    while pos < n:
        best = None
        for word, cost in zip(words, costs):
            if s.startswith(word, pos) and (best is None or cost < best[1]):
                best = (word, cost)
        if best is None:
            return [-1, 0]
        total += best[1]
        pos += len(best[0])
    return [total, 1]
