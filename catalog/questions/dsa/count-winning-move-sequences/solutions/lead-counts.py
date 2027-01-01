def count_winning_sequences(s: str) -> int:
    MOD = 10**9 + 7
    code = {"F": 0, "W": 1, "E": 2}  # each move beats the one before it, going round
    n = len(s)
    width = 2 * n + 1
    mid = n  # the column of lead 0: column mid + d holds lead d

    def gain(bob: int, alice: int) -> int:
        d = (bob - alice) % 3
        return 1 if d == 1 else (-1 if d == 2 else 0)

    # now[b][mid + d]: Bob's plays so far that end in move b with lead d
    now = [[0] * width for _ in range(3)]
    for b in range(3):
        now[b][mid + gain(b, code[s[0]])] = 1
    for r in range(1, n):
        alice = code[s[r]]
        before = now
        now = [[], [], []]
        for b in range(3):
            # Bob's move before this one was either of the other two, never b.
            one, two = (b + 1) % 3, (b + 2) % 3
            added = [(x + y) % MOD for x, y in zip(before[one], before[two])]
            g = gain(b, alice)
            if g == 1:
                added = [0] + added[:-1]
            elif g == -1:
                added = added[1:] + [0]
            now[b] = added
    wins = sum(sum(row[mid + 1:]) for row in now) % MOD
    return wins
