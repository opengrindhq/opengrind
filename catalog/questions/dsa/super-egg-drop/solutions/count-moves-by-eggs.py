def super_egg_drop(k: int, n: int) -> int:
    # covered[j]: floors that j eggs can settle with the drops so far
    covered = [0] * (k + 1)
    moves = 0
    while covered[k] < n:
        moves += 1
        for j in range(k, 0, -1):
            below = covered[j - 1]  # the egg breaks: one egg and one drop fewer
            above = covered[j]      # the egg survives: one drop fewer
            covered[j] = below + 1 + above
    return moves
