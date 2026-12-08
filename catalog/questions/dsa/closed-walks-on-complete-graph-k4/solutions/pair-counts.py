def count_closed_walks(n: int) -> int:
    MOD = 1000000007
    at_o, at_other = 1, 0
    for _ in range(n):
        at_o, at_other = (3 * at_other) % MOD, (at_o + 2 * at_other) % MOD
    return at_o
