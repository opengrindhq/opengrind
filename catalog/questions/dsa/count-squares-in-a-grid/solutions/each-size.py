MOD = 10**9 + 7


def count_squares(sizes: list[list[int]]) -> list[int]:
    answers = []
    for n, m in sizes:
        total = 0
        for k in range(1, min(n, m) + 1):
            total += (n - k + 1) * (m - k + 1)
        answers.append(total % MOD)
    return answers
