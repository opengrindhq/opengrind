MOD = 10 ** 9 + 7


def monkey_move(n: int) -> int:
    collisions = 0
    for moves in range(2 ** n):
        # Bit i of moves is 1 when monkey i steps clockwise.
        clockwise = [(moves >> i) & 1 for i in range(n)]
        ends = [(i + 1) % n if clockwise[i] else (i - 1) % n for i in range(n)]
        crossed = False
        for i in range(n):
            after = (i + 1) % n
            if clockwise[i] and not clockwise[after]:
                crossed = True
                break
        corners = len(set(ends))
        if crossed or corners < n:
            collisions += 1
    return collisions % MOD
