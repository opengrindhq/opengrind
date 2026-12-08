"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100


def random_matrix(rng):
    money = [[0] * N for _ in range(N)]
    for i in range(N):
        for j in range(N):
            if i != j:
                money[i][j] = rng.int(0, 100_000)
    return {"money": money}


def all_pairs_full(rng):
    # Every debt at the limit, so every balance is zero and the answer is 0.
    return {"money": [[0 if i == j else 100_000 for j in range(N)] for i in range(N)]}


def one_creditor(rng):
    # Everyone owes the last person the largest amount, so the answer is 99 times 100,000.
    money = [[0] * N for _ in range(N)]
    for i in range(N - 1):
        money[i][N - 1] = 100_000
    return {"money": money}
