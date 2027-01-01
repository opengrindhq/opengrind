from math import comb

MOD = 1_000_000_007


def count_great_arrays(n: int, m: int, k: int) -> int:
    size = m + 1
    # paths[r][q]: ways to go from one given value with r ones to any value with q ones, `jump` places away.
    # For a jump of 1 these are its partners: share k ones, and put the other q - k where it has a 0.
    paths = [[0] * size for _ in range(size)]
    for r in range(size):
        for q in range(k, size):
            paths[r][q] = comb(r, k) * comb(m - r, q - k) % MOD
    values = [comb(m, r) for r in range(size)]  # how many values have r ones

    def mat_mul(a, b):
        columns = list(zip(*b))
        return [[sum(x * y for x, y in zip(row, column)) % MOD for column in columns] for row in a]

    def mat_vec(a, v):
        return [sum(x * y for x, y in zip(row, v)) % MOD for row in a]

    ways = [1] * size  # good arrays of this length that end at one given value with r ones
    length = 1
    jump = 1
    while length < n:
        left = n - length
        if left & jump:  # this jump is one of the powers of two that add up to n - 1
            ways = mat_vec(paths, ways)
            length += jump
        paths = mat_mul(paths, paths)
        jump *= 2

    answer = sum(values[r] * ways[r] for r in range(size)) % MOD
    return answer
