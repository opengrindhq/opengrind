MOD = 10**9 + 7


def count_squares(sizes: list[list[int]]) -> list[int]:
    answers = []
    for n, m in sizes:
        s = min(n, m)
        ones = s * (s - 1) // 2
        squares = (s - 1) * s * (2 * s - 1) // 6
        total = s * n * m - (n + m) * ones + squares
        answers.append(total % MOD)
    return answers
