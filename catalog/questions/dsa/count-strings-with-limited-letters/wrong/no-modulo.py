def count_strings(n: int) -> int:
    # Wrong on purpose: the modulo is never applied, so large answers are not reduced.
    now = [[0, 0, 0], [0, 0, 0]]
    now[0][0] = 1
    for letter in range(1, n + 1):
        before = now
        now = [[0, 0, 0], [0, 0, 0]]
        for b in range(2):
            for c in range(3):
                v = before[b][c]
                now[b][c] += v
                if b < 1:
                    now[b + 1][c] += v
                if c < 2:
                    now[b][c + 1] += v
    total = sum(sum(row) for row in now)
    return total
