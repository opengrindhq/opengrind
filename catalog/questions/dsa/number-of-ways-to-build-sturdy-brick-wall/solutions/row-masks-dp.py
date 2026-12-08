def count_sturdy_walls(height: int, width: int, bricks: list[int]) -> int:
    MOD = 10**9 + 7
    # Each row is one way to fill the width, stored as the bit positions of its gaps.
    rows: list[int] = []

    def build(pos: int, gaps: int) -> None:
        if pos == width:
            rows.append(gaps)
            return
        for brick in bricks:
            nxt = pos + brick
            if nxt <= width:
                gap_bit = (1 << nxt) if nxt < width else 0
                build(nxt, gaps | gap_bit)

    build(0, 0)
    # ways[i] counts the sturdy walls of the current height whose top row is rows[i].
    ways = [1] * len(rows)
    for _ in range(height - 1):
        ways = [sum(w for w, other in zip(ways, rows) if (other & row) == 0) % MOD for row in rows]
    return sum(ways) % MOD
