def die_simulator(n: int, roll_max: list[int]) -> int:
    MOD = 10**9 + 7
    # ways[f][r] counts the sequences so far that end in face f, rolled exactly r times in a row.
    ways = [[0] * (cap + 1) for cap in roll_max]
    for f in range(6):
        ways[f][1] = 1
    for _ in range(n - 1):
        total = sum(sum(row) for row in ways) % MOD
        nxt = []
        for f, cap in enumerate(roll_max):
            row = [0] * (cap + 1)
            row[1] = (total - sum(ways[f])) % MOD
            for r in range(2, cap + 1):
                row[r] = ways[f][r - 1]
            nxt.append(row)
        ways = nxt
    return sum(sum(row) for row in ways) % MOD
