def super_egg_drop(k: int, n: int) -> int:
    # Wrong on purpose: keeps dropping while the floors settled do not go past n.
    covered = [0] * (k + 1)
    moves = 0
    while covered[k] <= n:
        moves += 1
        for j in range(k, 0, -1):
            covered[j] += covered[j - 1] + 1
    return moves
