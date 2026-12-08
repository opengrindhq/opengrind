MOD = 10**9 + 7


def count_squares(sizes: list[list[int]]) -> list[int]:
    # Wrong on purpose: the closed form runs to the larger side instead of the smaller one.
    answers = []
    for n, m in sizes:
        s = max(n, m)
        total = s * n * m - (n + m) * (s * (s - 1) // 2) + (s - 1) * s * (2 * s - 1) // 6
        answers.append(total % MOD)
    return answers
