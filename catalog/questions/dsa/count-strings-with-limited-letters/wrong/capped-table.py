def count_strings(n: int) -> int:
    # Wrong on purpose: the loop stops after 1000 letters, so longer strings get the 1000-letter answer.
    MOD = 1_000_000_007
    now = [[0, 0, 0], [0, 0, 0]]
    now[0][0] = 1
    for letter in range(1, min(n, 1000) + 1):
        before = now
        now = [[0, 0, 0], [0, 0, 0]]
        for b in range(2):
            for c in range(3):
                v = before[b][c]
                now[b][c] = (now[b][c] + v) % MOD
                if b < 1:
                    now[b + 1][c] = (now[b + 1][c] + v) % MOD
                if c < 2:
                    now[b][c + 1] = (now[b][c + 1] + v) % MOD
    total = sum(sum(row) for row in now) % MOD
    return total
