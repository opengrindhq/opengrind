def count_winning_sequences(s: str) -> int:
    # Wrong on purpose: a level score is counted as a win for Bob.
    MOD = 10**9 + 7
    code = {"F": 0, "W": 1, "E": 2}
    ways = {(-1, 0): 1}
    for c in s:
        new = {}
        for (last, lead), count in ways.items():
            for bob in range(3):
                if bob == last:
                    continue
                d = (bob - code[c]) % 3
                key = (bob, lead + (1 if d == 1 else (-1 if d == 2 else 0)))
                new[key] = (new.get(key, 0) + count) % MOD
        ways = new
    return sum(count for (last, lead), count in ways.items() if lead >= 0) % MOD
