def count_winning_sequences(s: str) -> int:
    # Wrong on purpose: every move may follow every move, so Bob can repeat himself.
    MOD = 10**9 + 7
    code = {"F": 0, "W": 1, "E": 2}
    n = len(s)
    ways = {0: 1}
    for c in s:
        new = {}
        for lead, count in ways.items():
            for bob in range(3):
                d = (bob - code[c]) % 3
                to = lead + (1 if d == 1 else (-1 if d == 2 else 0))
                new[to] = (new.get(to, 0) + count) % MOD
        ways = new
    return sum(count for lead, count in ways.items() if lead > 0) % MOD
