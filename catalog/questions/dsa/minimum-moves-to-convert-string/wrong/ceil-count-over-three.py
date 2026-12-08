def minimum_moves(s: str) -> int:
    # Wrong on purpose: packs the Xs three to a move, ignoring where they sit.
    x = s.count("X")
    return (x + 2) // 3
