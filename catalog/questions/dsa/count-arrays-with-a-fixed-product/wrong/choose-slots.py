from math import comb

MOD = 10**9 + 7


def ways_to_fill_array(queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: each prime's copies go into different slots, so one slot never takes the same prime twice.
    answers = []
    for n, k in queries:
        ways = 1
        rest = k
        p = 2
        while p * p <= rest:
            e = 0
            while rest % p == 0:
                rest //= p
                e += 1
            if e:
                ways = ways * comb(n, e) % MOD
            p += 1
        if rest > 1:
            ways = ways * n % MOD
        answers.append(ways)
    return answers
