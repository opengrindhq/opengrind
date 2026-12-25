def check_record(n: int) -> int:
    MOD = 10**9 + 7
    # now[a][l]: good records so far with a absences (0 or 1) that end in exactly l late days (0, 1 or 2)
    now = [[1, 0, 0], [0, 0, 0]]  # before day 1: one empty record
    for day in range(1, n + 1):
        before = now
        now = [[0, 0, 0], [0, 0, 0]]
        for a in range(2):
            for l in range(3):
                v = before[a][l]
                now[a][0] = (now[a][0] + v) % MOD              # P: ends the late run
                if a == 0:
                    now[1][0] = (now[1][0] + v) % MOD          # A: ends the late run, uses up the one absence
                if l < 2:
                    now[a][l + 1] = (now[a][l + 1] + v) % MOD  # L: makes the late run one longer
    total = sum(sum(row) for row in now) % MOD
    return total
