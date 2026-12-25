def count_strings(n: int) -> int:
    # Wrong on purpose: the limit on c is one instead of two.
    MOD = 1_000_000_007
    now = [[0, 0], [0, 0]]
    now[0][0] = 1
    for letter in range(1, n + 1):
        before = now
        now = [[0, 0], [0, 0]]
        for b in range(2):
            for c in range(2):
                v = before[b][c]
                now[b][c] = (now[b][c] + v) % MOD
                if b < 1:
                    now[b + 1][c] = (now[b + 1][c] + v) % MOD
                if c < 1:
                    now[b][c + 1] = (now[b][c + 1] + v) % MOD
    total = sum(sum(row) for row in now) % MOD
    return total
