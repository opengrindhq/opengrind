def shortest_missing_sequence(rolls: list[int], k: int) -> int:
    # Wrong on purpose: once the faces are all seen, they are never forgotten for the next piece.
    seen = set()
    pieces = 0
    for r in rolls:
        seen.add(r)
        if len(seen) == k:
            pieces += 1
    return pieces + 1
