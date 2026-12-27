def die_simulator(n: int, roll_max: list[int]) -> int:
    MOD = 10**9 + 7
    # now[f][r] counts the sequences so far that end in face f + 1, rolled exactly r times in a row.
    now = [[0] * (limit + 1) for limit in roll_max]
    for f in range(6):
        now[f][1] = 1
    for roll in range(2, n + 1):
        before = now
        total = sum(sum(row) for row in before) % MOD
        now = []
        for face in range(1, 7):
            limit = roll_max[face - 1]
            old = before[face - 1]
            own = sum(old)
            row = [0] * (limit + 1)
            row[1] = (total - own) % MOD  # a new run, after any other face
            for r in range(2, limit + 1):
                row[r] = old[r - 1]  # the same face again: its run is one longer
            now.append(row)
    return sum(sum(row) for row in now) % MOD
