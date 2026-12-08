def count_winning_sequences(s: str) -> int:
    # Wrong on purpose: the same lead counts, but the modulus is never applied.
    code = {"F": 0, "W": 1, "E": 2}
    alice = [code[c] for c in s]
    n = len(alice)
    width = 2 * n + 1
    mid = n

    def gain(bob: int, a: int) -> int:
        d = (bob - a) % 3
        return 1 if d == 1 else (-1 if d == 2 else 0)

    dp = [[0] * width for _ in range(3)]
    for b in range(3):
        dp[b][mid + gain(b, alice[0])] = 1
    for a in alice[1:]:
        total = [x + y + z for x, y, z in zip(dp[0], dp[1], dp[2])]
        nxt = []
        for b in range(3):
            rest = [t - x for t, x in zip(total, dp[b])]
            g = gain(b, a)
            if g == 1:
                rest = [0] + rest[:-1]
            elif g == -1:
                rest = rest[1:] + [0]
            nxt.append(rest)
        dp = nxt
    return sum(dp[b][i] for b in range(3) for i in range(mid + 1, width))
