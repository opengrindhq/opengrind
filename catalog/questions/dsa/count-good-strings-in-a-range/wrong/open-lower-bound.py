MOD = 10**9 + 7


def find_good_strings(n: int, s1: str, s2: str, evil: str) -> int:
    # Wrong on purpose: subtracts the good strings up to s1 but forgets that s1 itself is good and in range.
    m = len(evil)
    fail = [0] * m
    matched = 0
    for i in range(1, m):
        while matched and evil[i] != evil[matched]:
            matched = fail[matched - 1]
        if evil[i] == evil[matched]:
            matched += 1
        fail[i] = matched
    step = [[0] * 26 for _ in range(m)]
    for st in range(m):
        for c in range(26):
            if evil[st] == chr(97 + c):
                step[st][c] = st + 1
            elif st:
                step[st][c] = step[fail[st - 1]][c]
    moves = []
    for st in range(m):
        counts = {}
        for c in range(26):
            to = step[st][c]
            if to < m:
                counts[to] = counts.get(to, 0) + 1
        moves.append(list(counts.items()))

    def count_up_to(bound):
        ways = [0] * m
        tight = 0
        alive = True
        for i in range(n):
            nxt = [0] * m
            for st in range(m):
                w = ways[st]
                if w:
                    for to, mult in moves[st]:
                        nxt[to] = (nxt[to] + w * mult) % MOD
            if alive:
                limit = ord(bound[i]) - 97
                for c in range(limit):
                    to = step[tight][c]
                    if to < m:
                        nxt[to] = (nxt[to] + 1) % MOD
                tight = step[tight][limit]
                alive = tight < m
            ways = nxt
        return (sum(ways) + (1 if alive else 0)) % MOD

    return (count_up_to(s2) - count_up_to(s1)) % MOD
