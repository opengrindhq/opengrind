def monkey_move(n: int) -> int:
    # Wrong on purpose: looks only for shared corners, never for two monkeys crossing on an edge.
    collisions = 0
    for moves in range(2 ** n):
        ends = [(i + 1) % n if (moves >> i) & 1 else (i - 1) % n for i in range(n)]
        if len(set(ends)) < n:
            collisions += 1
    return collisions % (10 ** 9 + 7)
