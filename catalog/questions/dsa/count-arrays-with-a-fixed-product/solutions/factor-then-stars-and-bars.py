from math import comb

MOD = 10**9 + 7


def ways_to_fill_array(queries: list[list[int]]) -> list[int]:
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
                ways = ways * comb(n + e - 1, e) % MOD
            p += 1
        if rest > 1:
            # What is left is one prime to the first power: n ways to pick its slot.
            ways = ways * n % MOD
        answers.append(ways)
    return answers
