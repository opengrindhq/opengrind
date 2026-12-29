def count_sturdy_walls(height: int, width: int, bricks: list[int]) -> int:
    # Wrong on purpose: rows only clash when their joints are exactly the same.
    MOD = 10**9 + 7
    rows: list[int] = []

    def build(pos: int, joints: int) -> None:
        if pos == width:
            rows.append(joints)
            return
        for brick in bricks:
            nxt = pos + brick
            if nxt <= width:
                joint_bit = (1 << nxt) if nxt < width else 0
                build(nxt, joints | joint_bit)

    build(0, 0)
    ways = [1] * len(rows)
    for _ in range(height - 1):
        ways = [sum(w for w, other in zip(ways, rows) if other != row) % MOD for row in rows]
    return sum(ways) % MOD
