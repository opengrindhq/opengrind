def super_egg_drop(k: int, n: int) -> int:
    # Wrong on purpose: treats the eggs as unlimited, so it halves the floors every drop.
    moves = 0
    while (1 << moves) - 1 < n:
        moves += 1
    return moves
