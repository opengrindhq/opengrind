def check_record(n: int) -> int:
    MOD = 10**9 + 7
    # ways[a][l]: records with a absences (0 or 1) and l late days in a row at the end
    ways = [[0, 0, 0], [0, 0, 0]]
    ways[0][0] = 1
    for _ in range(n):
        nxt = [[0, 0, 0], [0, 0, 0]]
        for a in range(2):
            for l in range(3):
                v = ways[a][l]
                nxt[a][0] = (nxt[a][0] + v) % MOD              # present ends any late run
                if a == 0:
                    nxt[1][0] = (nxt[1][0] + v) % MOD          # absent uses up the allowed absence
                if l < 2:
                    nxt[a][l + 1] = (nxt[a][l + 1] + v) % MOD  # late extends the run
        ways = nxt
    return sum(sum(row) for row in ways) % MOD
