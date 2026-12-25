def count_strings(n: int) -> int:
    MOD = 1_000_000_007
    # now[b][c] counts the valid strings so far with b b's and c c's.
    now = [[0, 0, 0], [0, 0, 0]]
    now[0][0] = 1  # before the first letter: only the empty string
    for letter in range(1, n + 1):
        before = now
        now = [[0, 0, 0], [0, 0, 0]]
        for b in range(2):
            for c in range(3):
                v = before[b][c]
                now[b][c] = (now[b][c] + v) % MOD              # add an a
                if b < 1:
                    now[b + 1][c] = (now[b + 1][c] + v) % MOD  # add a b
                if c < 2:
                    now[b][c + 1] = (now[b][c + 1] + v) % MOD  # add a c
    total = sum(sum(row) for row in now) % MOD
    return total
