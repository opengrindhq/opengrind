MOD = 10**9 + 7


def count_squares(sizes: list[list[int]]) -> list[int]:
    answers = []
    for n, m in sizes:
        shorter = min(n, m)
        full = shorter * n * m  # as if every size could start in every cell
        lines = shorter * (shorter - 1) // 2  # 0 + 1 + ... + (shorter - 1)
        taken = (n + m) * lines  # the rows and the columns that are too close to an edge
        corners = (shorter - 1) * shorter * (2 * shorter - 1) // 6  # the squares of the same numbers, added up
        total = full - taken + corners
        answers.append(total % MOD)
    return answers
