MOD = 10**9 + 7


def count_squares(sizes: list[list[int]]) -> list[int]:
    answers = []
    for n, m in sizes:
        shorter = min(n, m)
        total = 0
        for k in range(1, shorter + 1):
            rows = n - k + 1
            columns = m - k + 1
            places = rows * columns
            total += places
        answers.append(total % MOD)
    return answers
