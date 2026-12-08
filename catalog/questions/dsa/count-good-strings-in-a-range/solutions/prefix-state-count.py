MOD = 10**9 + 7


def find_good_strings(n: int, s1: str, s2: str, evil: str) -> int:
    m = len(evil)
    # fail[i]: length of the longest proper prefix of evil that is also a suffix of evil[:i + 1].
    fail = [0] * m
    matched = 0
    for i in range(1, m):
        while matched and evil[i] != evil[matched]:
            matched = fail[matched - 1]
        if evil[i] == evil[matched]:
            matched += 1
        fail[i] = matched
    # step[st][c]: matched length after reading letter c from matched length st. A value of m means evil appeared.
    step = [[0] * 26 for _ in range(m)]
    for st in range(m):
        for c in range(26):
            if evil[st] == chr(97 + c):
                step[st][c] = st + 1
            elif st:
                step[st][c] = step[fail[st - 1]][c]
    # moves[st]: (next matched length, how many letters lead there), leaving out the letters that finish evil.
    moves = []
    for st in range(m):
        counts = {}
        for c in range(26):
            to = step[st][c]
            if to < m:
                counts[to] = counts.get(to, 0) + 1
        moves.append(list(counts.items()))

    def count_up_to(bound):
        # Good strings of length n that are at most bound, and whether bound itself is good.
        ways = [0] * m  # strings already below bound's prefix, by matched length
        tight = 0  # matched length of bound's own prefix
        alive = True  # bound's prefix so far does not contain evil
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
        return (sum(ways) + (1 if alive else 0)) % MOD, alive

    upper, _ = count_up_to(s2)
    lower, s1_good = count_up_to(s1)
    return (upper - lower + (1 if s1_good else 0)) % MOD
