MOD = 10**9 + 7


def string_count(n: int) -> int:
    # now[e][seen]: strings with e copies of e (2 means two or more).
    # seen is 0 for no l and no t, 1 for l, 2 for t, 3 for both.
    now = [[0] * 4 for _ in range(3)]
    now[0][0] = 1  # the empty string
    for letter in range(1, n + 1):
        before = now
        now = [[0] * 4 for _ in range(3)]
        for e in range(3):
            for seen in range(4):
                ways = before[e][seen]
                now[e][seen] += 23 * ways          # any letter but l, e and t
                now[e][seen | 1] += ways           # an l
                now[e][seen | 2] += ways           # a t
                now[min(2, e + 1)][seen] += ways   # an e
        now = [[ways % MOD for ways in line] for line in now]
    return now[2][3]
