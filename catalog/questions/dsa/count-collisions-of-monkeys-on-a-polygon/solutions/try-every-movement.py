def monkey_move(n: int) -> int:
    collisions = 0
    for moves in range(2 ** n):
        clockwise = [(moves >> i) & 1 for i in range(n)]
        ends = [(i + 1) % n if clockwise[i] else (i - 1) % n for i in range(n)]
        crossed = any(clockwise[i] and not clockwise[(i + 1) % n] for i in range(n))
        if crossed or len(set(ends)) < n:
            collisions += 1
    return collisions % (10 ** 9 + 7)
