from math import comb

MOD = 1_000_000_007


def count_great_arrays(n: int, m: int, k: int) -> int:
    size = m + 1
    # partners[r][q]: how many values with q ones may sit next to one given value with r ones.
    partners = [[0] * size for _ in range(size)]
    for r in range(size):
        shared = comb(r, k)  # which k of its ones both values have
        free = m - r  # the places where it has a 0
        for q in range(k, size):
            partners[r][q] = shared * comb(free, q - k)

    values = [comb(m, r) for r in range(size)]  # how many values have r ones
    ways = [1] * size  # good arrays of this length that end at one given value with r ones
    for length in range(2, n + 1):
        before = ways
        ways = [0] * size
        for r in range(size):
            total = 0
            for q in range(size):
                total += partners[r][q] * before[q]
            ways[r] = total % MOD

    answer = sum(values[r] * ways[r] for r in range(size)) % MOD
    return answer
