def super_egg_drop(k: int, n: int) -> int:
    # covered[j]: floors that j eggs can settle with the drops so far
    covered = [0] * (k + 1)
    moves = 0
    while covered[k] < n:
        moves += 1
        for j in range(k, 0, -1):
            covered[j] += covered[j - 1] + 1
    return moves
