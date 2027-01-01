MOD = 10**9 + 7


def find_good_strings(n: int, s1: str, s2: str, evil: str) -> int:
    m = len(evil)
    # fail[end]: length of the longest proper prefix of evil that is also a suffix of evil[:end + 1].
    fail = [0] * m
    matched = 0
    for end in range(1, m):
        while matched and evil[end] != evil[matched]:
            matched = fail[matched - 1]
        if evil[end] == evil[matched]:
            matched += 1
        fail[end] = matched
    # step[st][c]: matched length after reading letter c from matched length st. A value of m means evil appeared.
    step = []
    for st in range(m):
        back = fail[st - 1] if st else 0  # the shorter match left when the next letter doesn't continue
        row = list(step[back]) if st else [0] * 26
        row[ord(evil[st]) - 97] = st + 1
        step.append(row)
    # moves[st]: (next matched length, how many letters lead there), leaving out the letters that finish evil.
    moves = [[(to, row.count(to)) for to in range(m) if to in row] for row in step]

    def count_up_to(bound):
        # Good strings of length n that are at most bound, and whether bound itself is good.
        ways = [0] * m  # strings already below bound's prefix, by matched length
        tight = 0  # matched length of bound's own prefix
        alive = True  # bound's prefix so far does not contain evil
        for i in range(n):
            letter = bound[i]
            before = ways
            carried = [0] * m  # strings that were already below, one letter longer
            for st in range(m):
                if before[st]:
                    for to, mult in moves[st]:
                        carried[to] = (carried[to] + before[st] * mult) % MOD
            joined = [0] * m  # strings that go below the bound at this letter
            if alive:
                limit = ord(letter) - 97  # how many letters are smaller
                smaller = step[tight][:limit]  # where each of them leads
                joined = [smaller.count(st) for st in range(m)]
                tight = step[tight][limit]
                alive = tight < m
            after = [(carried[st] + joined[st]) % MOD for st in range(m)]
            ways = after
        total = (sum(ways) + (1 if alive else 0)) % MOD
        return total, alive

    upper, _ = count_up_to(s2)
    lower, s1_good = count_up_to(s1)
    answer = (upper - lower + (1 if s1_good else 0)) % MOD
    return answer
