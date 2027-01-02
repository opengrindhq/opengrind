def nth_term(n: int) -> int:
    MOD = 10**9 + 7
    older, newer = 1, 1
    for position in range(2, n + 1):
        value = (2 * newer + 3 * older) % MOD
        older, newer = newer, value
    return newer
