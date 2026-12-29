def count_sturdy_walls(height: int, width: int, bricks: list[int]) -> int:
    MOD = 10**9 + 7
    # One number for each way to fill a row: bit p is set when two bricks meet p units from the left.
    rows: list[int] = []

    def build(pos: int, joints: int) -> None:
        if pos == width:
            rows.append(joints)
            return
        for brick in bricks:
            nxt = pos + brick
            if nxt <= width:
                # The right end of the row is not a joint.
                joint_bit = (1 << nxt) if nxt < width else 0
                build(nxt, joints | joint_bit)

    build(0, 0)
    # ways[i] counts the sturdy walls of the current height whose top row is rows[i].
    ways = [1] * len(rows)
    for tall in range(2, height + 1):
        taller: list[int] = []
        for top, row in enumerate(rows):
            # The rows that share no joint with this one may lie right under it.
            fits = [under for under, other in enumerate(rows) if (other & row) == 0]
            below = [ways[under] for under in fits]
            count = sum(below) % MOD
            taller.append(count)
        ways = taller
    return sum(ways) % MOD
