import bisect


def get_results(queries: list[list[int]]) -> list[bool]:
    obstacles = []
    results = []
    for query in queries:
        if query[0] == 1:
            bisect.insort(obstacles, query[1])
            continue
        x, block = query[1], query[2]
        # Each piece is where it starts, where it ends and its length.
        pieces = []
        start = 0
        for spot in obstacles:
            if spot >= x:
                break
            pieces.append([start, spot, spot - start])
            start = spot
        pieces.append([start, x, x - start])
        widest = max(piece[2] for piece in pieces)
        fits = widest >= block
        results.append(fits)
    return results
